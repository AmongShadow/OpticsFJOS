using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cun.Optica.Presentation.Web.Pages.Account
{
    public class LogoutModel : PageModel
    {
        #region Methods
        public IActionResult OnGet()
        {
            HttpContext.Session.Clear();
            TempData.Clear();

            Response.Headers.CacheControl = "no-cache, no-store, must-revalidate";
            Response.Headers.Pragma = "no-cache";
            Response.Headers.Expires = "0";

            return RedirectToPage("/Account/Login");
        }
        #endregion
    }
}
