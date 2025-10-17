using Cun.Optica.Presentation.Web.Models;
using Cun.Optica.Presentation.Web.Models.Account;
using Cun.Optica.Presentation.Web.Models.Catalog;
using Cun.Optica.Presentation.Web.Services.Interfaces;
using Cun.Optica.Presentation.Web.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;

namespace Cun.Optica.Presentation.Web.Pages.Users
{
    public class IndexModel(ICatalogService catalogService, IUserService userService, IOptions<ApiSettings> apiSettings) : PageModel
    {
        #region Globals
        private readonly ApiSettings _apiSettings = apiSettings.Value;
        private readonly ICatalogService _catalogService = catalogService;
        private readonly IUserService _userService = userService;
        #endregion

        #region Properties

        [BindProperty]
        public UserRegisterDto NewUser { get; set; } = new();

        [BindProperty]
        public UserDataDto UserData { get; set; } = new();

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public SelectList? DocumentTypes { get; set; }
        public SelectList? Profiles { get; set; }
        public List<UserDataDto> Users = [];
        #endregion

        #region Methods Async
        public async Task<IActionResult> OnGetAsync()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Token")))
                return RedirectToPage("/Account/Login");

            Response.Headers.CacheControl = "no-cache, no-store, must-revalidate";
            Response.Headers.Pragma = "no-cache";
            Response.Headers.Expires = "0";

            await LoadPageDataAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var result = await _userService.CreateUser(NewUser);

            if (result.Status)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToPage();
            }

            ErrorMessage = result.Message;
            await LoadPageDataAsync();
            return Page();
        }

        public async Task<JsonResult> OnGetLoadUserAsync(string numberDocument)
        {
            var response = await _userService.GetUserByDocument(numberDocument);
            if (response.Status && response.Data != null)
            {
                return new JsonResult(response.Data);
            }
            return new JsonResult(new { error = true, message = response.Message });
        }

        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var result = await _userService.UpdateUser(UserData);

            if (result.Status)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToPage();
            }

            ErrorMessage = result.Message;
            await LoadPageDataAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostUpdatePasswordAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var data = (await _userService.GetUserByDocument(UserData.DocumentNumber!)).Data ?? null;
            var result = await _userService.UpdatePassword(data!);

            if (result.Status)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToPage();
            }

            ErrorMessage = result.Message;
            await LoadPageDataAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostUpdateProfileAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var data = (await _userService.GetUserByDocument(UserData.DocumentNumber!)).Data ?? null;
            data!.Profile = UserData.Profile;

            var result = await _userService.UpdateProfile(data!);

            if (result.Status)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToPage();
            }

            ErrorMessage = result.Message;
            await LoadPageDataAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostUpdateStatusAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var data = (await _userService.GetUserByDocument(UserData.DocumentNumber!)).Data ?? null;
            data!.Status = UserData.Status;

            var result = await _userService.UpdateStatusUser(data!);

            if (result.Status)
            {
                TempData["SuccessMessage"] = result.Message;

                if (Guid.Parse(HttpContext!.Session!.GetString("User")!) == data.IdUser)
                    return RedirectToPage("/Account/Logout");

                return RedirectToPage();
            }

            ErrorMessage = result.Message;
            await LoadPageDataAsync();
            return Page();
        }
        #endregion

        #region Methods
        private async Task LoadPageDataAsync()
        {
            DocumentTypes = CreateSelectList.CreateCatalogSelectList(
                (await _catalogService.GetCatalogAsync(_apiSettings.Catalogs["documenttype"].GetAll!)).Data ?? []
            );

            Profiles = CreateSelectList.CreateCatalogSelectList(
                (await _catalogService.GetCatalogAsync(_apiSettings.Catalogs["profile"].GetAll!)).Data ?? []
            );

            Users = (await _userService.GetAllUsers()).Data!.OrderByDescending(p => p.DocumentNumber).ToList() ?? [];
        }
        #endregion
    }
}
