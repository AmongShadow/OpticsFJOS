using Cun.Optica.Core.Application.DTOs;
using Cun.Optica.Core.Domain.Entities;

namespace Cun.Optica.Core.Application.Services.User
{
    public class UsersService(IUsersRepository usersRepository) : IUsersService
    {
        #region Globals
        private readonly IUsersRepository _usersRepository = usersRepository;
        #endregion

        #region Methods Async
        public async Task<ApiResponse<UserDataDto>> LoginAsync(LoginDto loginDto)
            => await _usersRepository.LoginAsync(loginDto);
        
        public async Task<ApiResponse<string>> InsertUserAsync(UserRegisterDto userRegisterDto)
            => await _usersRepository.InsertUserAsync(userRegisterDto);
        
        public async Task<ApiResponse<string>> UpdateUserDataAsync(UserDataDto userDataDto)
            => await _usersRepository.UpdateUserDataAsync(userDataDto);
        
        public async Task<ApiResponse<string>> UpdatePasswordAsync(UserDataDto userDataDto)
            => await _usersRepository.UpdatePasswordAsync(userDataDto);
        
        public async Task<ApiResponse<string>> UpdateProfileAsync(UserDataDto userDataDto)
            => await _usersRepository.UpdateProfileAsync(userDataDto);
        
        public async Task<ApiResponse<string>> UpdateStatusUserAsync(UserDataDto userDataDto)
            => await _usersRepository.UpdateStatusUserAsync(userDataDto);

        public async Task<ApiResponse<UserDataDto>> GetUserByDocumentAsync(string numberDocument)
            => await _usersRepository.GetUserByDocumentAsync(numberDocument);

        public async Task<ApiResponse<List<UserDataDto>>> GetAllUsersAsync()
            => await _usersRepository.GetAllUsersAsync();
        #endregion
    }
}
