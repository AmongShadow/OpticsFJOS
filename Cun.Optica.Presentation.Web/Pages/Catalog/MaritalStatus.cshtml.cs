using Cun.Optica.Presentation.Web.Models;
using Cun.Optica.Presentation.Web.Models.Catalog;
using Cun.Optica.Presentation.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace Cun.Optica.Presentation.Web.Pages.Catalog
{
    public class MaritalStatusModel(ICatalogService catalogService, IOptions<ApiSettings> apiSettings) : PageModel
    {
        #region Globals
        private readonly ApiSettings _apiSettings = apiSettings.Value;
        private readonly ICatalogService _catalogService = catalogService;
        #endregion

        #region Properties
        [BindProperty]
        public CatalogDto NewMaritalStatus { get; set; } = new();

        [BindProperty]
        public CatalogDto MaritalStatus { get; set; } = new();

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public List<CatalogDto> MaritalStatuses { get; set; } = [];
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

            var result = await _catalogService.InsertCatalogAsync(_apiSettings.Catalogs["maritalstatus"].Insert!, NewMaritalStatus);

            if (result.Status)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToPage();
            }

            ErrorMessage = result.Message;
            await LoadPageDataAsync();
            return Page();
        }

        public async Task<JsonResult> OnGetLoadDataAsync(int id)
        {
            var response = await _catalogService.GetCatalogAsync(_apiSettings.Catalogs["maritalstatus"].GetAll!);

            if (response.Status && response.Data != null)
            {
                var data = response.Data.FirstOrDefault(p => p.Id == id);
                return new JsonResult(data);
            }
            return new JsonResult(new { error = true, message = response.Message });
        }

        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadPageDataAsync();
                return Page();
            }

            var result = await _catalogService.UpdateCatalogAsync(_apiSettings.Catalogs["maritalstatus"].Update!, MaritalStatus); ;

            if (result.Status)
            {
                TempData["SuccessMessage"] = result.Message;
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
            MaritalStatuses = (await _catalogService.GetCatalogAsync(_apiSettings.Catalogs["maritalstatus"].GetAll!)).Data ?? [];
        }
        #endregion
    }
}
