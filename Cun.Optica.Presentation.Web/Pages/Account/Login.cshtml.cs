using Cun.Optica.Presentation.Web.Models.Account;
using Cun.Optica.Presentation.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cun.Optica.Presentation.Web.Pages.Account
{
    public class LoginModel(IUserService userService) : PageModel
    {
        #region Globals
        private readonly IUserService _userService = userService;
        #endregion

        #region Properties
        [BindProperty]
        public string? Email { get; set; }

        [BindProperty]
        public string? Password { get; set; }

        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }
        #endregion

        #region Methods Async
        public async Task<IActionResult> OnPostAsync()
        {
            var loginRequest = new LoginDto { Email = Email!, Password = Password! };

            var loginResponse = await _userService.LoginAsync(loginRequest);

            if (!loginResponse.Status)
            {
                ErrorMessage = loginResponse.Message ?? "Credenciales inválidas.";
                return Page();
            }

            HttpContext.Session.SetString("Token", loginResponse.Data!.Token!);
            HttpContext.Session.SetString("Name", $"{loginResponse.Data!.FirstName!} {loginResponse.Data!.LastName!}");
            HttpContext.Session.SetString("User", $"{loginResponse.Data!.IdUser!}");

            return RedirectToPage("/Home/Index");
        }
        #endregion
    }
}
