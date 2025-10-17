using Cun.Optica.Presentation.Web.Models;
using Cun.Optica.Presentation.Web.Models.Account;

namespace Cun.Optica.Presentation.Web.Services.Interfaces
{
    public interface IUserService
    {
        Task<ApiResponse<UserDataDto>> LoginAsync(LoginDto loginRequest);
        Task<ApiResponse<string>> CreateUser(UserRegisterDto userRegisterDto);
        Task<ApiResponse<string>> UpdateUser(UserDataDto userDataDto);
        Task<ApiResponse<string>> UpdatePassword(UserDataDto userDataDto);
        Task<ApiResponse<string>> UpdateProfile(UserDataDto userDataDto);
        Task<ApiResponse<string>> UpdateStatusUser(UserDataDto userDataDto);
        Task<ApiResponse<UserDataDto>> GetUserByDocument(string numberDocument);
        Task<ApiResponse<List<UserDataDto>>> GetAllUsers();
    }
}
