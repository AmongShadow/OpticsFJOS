using Cun.Optica.Core.Application.DTOs;
using Cun.Optica.Core.Domain.Entities;

namespace Cun.Optica.Core.Application.Services.User
{
    public interface IUsersRepository
    {
        Task<ApiResponse<UserDataDto>> LoginAsync(LoginDto loginDto);
        Task<ApiResponse<string>> InsertUserAsync(UserRegisterDto userRegisterDto);
        Task<ApiResponse<string>> UpdateUserDataAsync(UserDataDto userDataDto);
        Task<ApiResponse<string>> UpdatePasswordAsync(UserDataDto userDataDto);
        Task<ApiResponse<string>> UpdateProfileAsync(UserDataDto userDataDto);
        Task<ApiResponse<string>> UpdateStatusUserAsync(UserDataDto userDataDto);
        Task<ApiResponse<UserDataDto>> GetUserByDocumentAsync(string NumberDocument);
        Task<ApiResponse<List<UserDataDto>>> GetAllUsersAsync();
    }
}
