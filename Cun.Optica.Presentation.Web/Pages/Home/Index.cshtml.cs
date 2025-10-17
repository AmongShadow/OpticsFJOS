using Cun.Optica.Presentation.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cun.Optica.Presentation.Web.Pages
{
    public class IndexModel : PageModel
    {
        #region Properties
        [BindProperty]
        public string UserName { get; set; } = string.Empty;
        #endregion

        #region Methods
        public IActionResult OnGet()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Token")))
                return RedirectToPage("/Account/Login");

            Response.Headers.CacheControl = "no-cache, no-store, must-revalidate";
            Response.Headers.Pragma = "no-cache";
            Response.Headers.Expires = "0";

            UserName = HttpContext.Session.GetString("Name")!;

            return Page();
        }
        #endregion
    }
}
