using Cun.Optica.Core.Application.Const;
using Cun.Optica.Core.Application.DTOs;
using Cun.Optica.Core.Application.Services.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cun.Optica.Presentation.Api.Controllers
{
    [Authorize]
    [Route("api/users")]
    [ApiController]
    public class UsersController(IUsersService usersService) : ControllerBase
    {
        #region Globals
        private readonly IUsersService _usersService = usersService;
        #endregion

        #region Services
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> PostLoginAsync(LoginDto loginDto)
        {
            try
            {
                var response = await _usersService.LoginAsync(loginDto);

                if (response.Status)
                    return new OkObjectResult(response);
                else
                    return new BadRequestObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new ApiResponse<string>(ApplicationConst.Bad, ex.Message));
            }
        }

        [AllowAnonymous]
        [HttpPost("insertuser")]
        public async Task<IActionResult> PostInsertUserAsync(UserRegisterDto userRegisterDto)
        {
            try
            {
                var response = await _usersService.InsertUserAsync(userRegisterDto);

                if (response.Status)
                    return new OkObjectResult(response);
                else
                    return new BadRequestObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new ApiResponse<string>(ApplicationConst.Bad, ex.Message));
            }
        }

        [HttpPost("updateuserdata")]
        public async Task<IActionResult> PostUpdateUserDataAsync(UserDataDto userDataDto)
        {
            try
            {
                var response = await _usersService.UpdateUserDataAsync(userDataDto);

                if (response.Status)
                    return new OkObjectResult(response);
                else
                    return new BadRequestObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new ApiResponse<string>(ApplicationConst.Bad, ex.Message));
            }
        }

        [HttpPost("updatepassword")]
        public async Task<IActionResult> PostUpdatePasswordAsync(UserDataDto userDataDto)
        {
            try
            {
                var response = await _usersService.UpdatePasswordAsync(userDataDto);

                if (response.Status)
                    return new OkObjectResult(response);
                else
                    return new BadRequestObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new ApiResponse<string>(ApplicationConst.Bad, ex.Message));
            }
        }

        [HttpPost("updateprofile")]
        public async Task<IActionResult> PostUpdateProfileAsync(UserDataDto userDataDto)
        {
            try
            {
                var response = await _usersService.UpdateProfileAsync(userDataDto);

                if (response.Status)
                    return new OkObjectResult(response);
                else
                    return new BadRequestObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new ApiResponse<string>(ApplicationConst.Bad, ex.Message));
            }
        }

        [HttpPost("updatestatususer")]
        public async Task<IActionResult> PostUpdateStatusUserAsync(UserDataDto userDataDto)
        {
            try
            {
                var response = await _usersService.UpdateStatusUserAsync(userDataDto);

                if (response.Status)
                    return new OkObjectResult(response);
                else
                    return new BadRequestObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new ApiResponse<string>(ApplicationConst.Bad, ex.Message));
            }
        }

        [HttpGet("getuserbydocument/{numberDocument}")]
        public async Task<IActionResult> PostGetUserByDocumentAsync([FromRoute] string numberDocument)
        {
            try
            {
                var response = await _usersService.GetUserByDocumentAsync(numberDocument);

                if (response.Status)
                    return new OkObjectResult(response);
                else
                    return new BadRequestObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new ApiResponse<string>(ApplicationConst.Bad, ex.Message));
            }
        }

        [HttpGet("getallusers")]
        public async Task<IActionResult> GetAllUsersAsync()
        {
            try
            {
                var response = await _usersService.GetAllUsersAsync();

                if (response.Status)
                    return new OkObjectResult(response);
                else
                    return new BadRequestObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new ApiResponse<string>(ApplicationConst.Bad, ex.Message));
            }
        }
        #endregion
    }
}
