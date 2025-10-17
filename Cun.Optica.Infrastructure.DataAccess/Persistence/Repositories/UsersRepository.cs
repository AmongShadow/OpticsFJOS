using Cun.Optica.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Cun.Optica.Core.Application.Services.User;
using Cun.Optica.Core.Application.DTOs;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Cun.Optica.Core.Application.Const;

namespace Cun.Optica.Infrastructure.DataAccess.Persistence.Repositories
{
    public class UsersRepository(OpticsDbContext context, IConfiguration configuration) : IUsersRepository
    {
        #region Globals
        private readonly OpticsDbContext _context = context;
        #endregion

        #region Methods Async
        public async Task<ApiResponse<UserDataDto>> LoginAsync(LoginDto loginDto)
        {
            var getUser = await FindUserByEmail(loginDto.Email);
            if (getUser == null) return new ApiResponse<UserDataDto>(false, ApplicationConst.UserNotFound);

            bool checkPassword = BCrypt.Net.BCrypt.Verify(loginDto.Password, getUser.Password);
            
            if (checkPassword)
            {
                var user = new UserDataDto()
                {
                    IdUser = getUser.IdUser,
                    IdDocumentType = getUser.IdDocumentType,
                    DocumentType = getUser.DocumentTypes!.Name,
                    DocumentNumber = getUser.DocumentNumber,
                    FirstName = getUser.FirstName,
                    LastName = getUser.LastName,
                    Email = getUser.Email,
                    Profile = getUser.Profile,
                    ProfileName = getUser.Profiles!.ProfileName,
                    Status = getUser.Status,
                    Token = GenericToken(getUser)
                };

                return new ApiResponse<UserDataDto>(true, ApplicationConst.LoginSuccess, user);
            }
            else
                return new ApiResponse<UserDataDto>(false, ApplicationConst.CredentialsError);
        }

        public async Task<ApiResponse<string>> InsertUserAsync(UserRegisterDto userRegisterDto)
        {
            bool verifySecretKey = BCrypt.Net.BCrypt.Verify(userRegisterDto.SecretKey, configuration["Key:Secret"]);

            if (userRegisterDto.Profile == 1 && !verifySecretKey)
                return new ApiResponse<string>(false, ApplicationConst.SecretKeyInvalid);

            var getUser = await EmailExists(userRegisterDto.Email);
            if (getUser) return new ApiResponse<string>(false, ApplicationConst.UserDuplicated);

            var newUser = new Users()
            {
                IdDocumentType = userRegisterDto.IdDocumentType,
                DocumentNumber = userRegisterDto.DocumentNumber,
                FirstName = userRegisterDto.FirstName,
                LastName = userRegisterDto.LastName,
                Email = userRegisterDto.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(userRegisterDto.Password),
                CreateDate = DateTime.Now,
                Profile = userRegisterDto.Profile,
                Status = true
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return new ApiResponse<string>(true, ApplicationConst.RegisterCompleted, newUser.IdUser.ToString());
        }

        public async Task<ApiResponse<string>> UpdateUserDataAsync(UserDataDto userDataDto)
        {
            var getUser = await FindUserById(userDataDto.IdUser!);
            if (getUser == null) return new ApiResponse<string>(false, ApplicationConst.UserNotFound);

            getUser.FirstName = userDataDto.FirstName!;
            getUser.LastName = userDataDto.LastName!;
            getUser.Email = userDataDto.Email!;
            getUser.ModifyDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return new ApiResponse<string>(true, ApplicationConst.UsersUpdate);
        }

        public async Task<ApiResponse<string>> UpdatePasswordAsync(UserDataDto userDataDto)
        {
            var getUser = await FindUserById(userDataDto.IdUser!);
            if (getUser == null) return new ApiResponse<string>(false, ApplicationConst.UserNotFound);

            getUser.Password = BCrypt.Net.BCrypt.HashPassword(userDataDto.Password);
            getUser.ModifyDate = DateTime.Now;

            await _context.SaveChangesAsync();
            
            return new ApiResponse<string>(true, ApplicationConst.UsersUpdatePassword);
        }

        public async Task<ApiResponse<string>> UpdateProfileAsync(UserDataDto userDataDto)
        {
            bool verifySecretKey = BCrypt.Net.BCrypt.Verify(userDataDto.SecretKey, configuration["Key:Secret"]);

            if (userDataDto.Profile == 1 && !verifySecretKey)
                return new ApiResponse<string>(false, ApplicationConst.SecretKeyInvalid);

            var getUser = await FindUserById(userDataDto.IdUser!);
            if (getUser == null) return new ApiResponse<string>(false, ApplicationConst.UserNotFound);

            getUser.Profile = userDataDto.Profile;
            getUser.ModifyDate = DateTime.Now;

            await _context.SaveChangesAsync();
            
            return new ApiResponse<string>(true, ApplicationConst.UsersUpdateProfile);
        }

        public async Task<ApiResponse<string>> UpdateStatusUserAsync(UserDataDto userDataDto)
        {
            var getUser = await FindUserById(userDataDto.IdUser!);
            if (getUser == null) return new ApiResponse<string>(false, ApplicationConst.UserNotFound);

            getUser.Status = userDataDto.Status;
            getUser.ModifyDate = DateTime.Now;

            await _context.SaveChangesAsync();
            
            return new ApiResponse<string>(true, ApplicationConst.UsersUpdateStatus);
        }

        public async Task<ApiResponse<UserDataDto>> GetUserByDocumentAsync(string numberDocument)
        {
            var getUser = await FindUserByDocument(numberDocument);
            if (getUser == null) return new ApiResponse<UserDataDto>(false, ApplicationConst.UsersNotData);

            var user = new UserDataDto()
            {
                IdUser = getUser.IdUser,
                IdDocumentType = getUser.IdDocumentType,
                DocumentType = getUser.DocumentTypes!.Name,
                DocumentNumber = getUser.DocumentNumber,
                FirstName = getUser.FirstName,
                LastName = getUser.LastName,
                Email = getUser.Email,
                Profile = getUser.Profile,
                ProfileName = getUser.Profiles!.ProfileName,
                Status = getUser.Status
            };

            return new ApiResponse<UserDataDto>(true, ApplicationConst.Empty, user);
        }

        public async Task<ApiResponse<List<UserDataDto>>> GetAllUsersAsync()
        {
            var getUsers = await GetAllUsers();
            if (getUsers == null) return new ApiResponse<List<UserDataDto>>(false, ApplicationConst.UsersNotData);
            
            var users = new List<UserDataDto>();

            foreach (var item in getUsers!)
            {
                var user = new UserDataDto()
                {
                    IdUser = item.IdUser,
                    IdDocumentType = item.IdDocumentType,
                    DocumentType = item.DocumentTypes!.Name,
                    DocumentNumber = item.DocumentNumber,
                    FirstName = item.FirstName,
                    LastName = item.LastName,
                    Email = item.Email,
                    Profile = item.Profile,
                    ProfileName = item.Profiles!.ProfileName,
                    Status = item.Status
                };

                users.Add(user);
            }

            return new ApiResponse<List<UserDataDto>>(true, ApplicationConst.Empty, users);
        }
        #endregion

        #region Consults Db
        private async Task<Users?> FindUserByEmail(string email) 
            => await _context.Users
                .Include(p => p.Profiles)
                .Include(td => td.DocumentTypes)
            .FirstOrDefaultAsync(u => u.Email == email && u.Status);

        private async Task<bool> EmailExists(string email)
            => await _context.Users.AnyAsync(u => u.Email == email);

        private async Task<Users?> FindUserByDocument(string document) 
            => await _context.Users
                .Include(p => p.Profiles)
                .Include(td => td.DocumentTypes)
            .FirstOrDefaultAsync(u => u.DocumentNumber == document);

        private async Task<Users?> FindUserById(Guid idUser)
            => await _context.Users
                .Include(p => p.Profiles)
                .Include(td => td.DocumentTypes)
            .FirstOrDefaultAsync(u => u.IdUser == idUser);

        private async Task<List<Users>> GetAllUsers()
            => await _context.Users
                .Include(p => p.Profiles)
                .Include(td => td.DocumentTypes)
            .ToListAsync();
        #endregion

        #region Methods
        private string GenericToken(Users users)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            
            var userClaims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, users.IdUser.ToString()),
                new Claim(ClaimTypes.Email, users.Email),
            };
            
            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: userClaims,
                expires: DateTime.Now.AddHours(3),
                signingCredentials: credentials
                );
            
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        #endregion
    }
}
