using Cun.Optica.Presentation.Web.Models;
using Cun.Optica.Presentation.Web.Models.Catalog;
using Cun.Optica.Presentation.Web.Models.Patient;
using Cun.Optica.Presentation.Web.Services.Interfaces;
using Cun.Optica.Presentation.Web.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;

namespace Cun.Optica.Presentation.Web.Pages.Patients
{
    public class IndexModel(ICatalogService catalogService, IPatientService patientService, IOptions<ApiSettings> apiSettings) : PageModel
    {
        #region Globals
        private readonly ApiSettings _apiSettings = apiSettings.Value;
        private readonly ICatalogService _catalogService = catalogService;
        private readonly IPatientService _patientService = patientService;
        #endregion

        #region Properties
        [BindProperty]
        public PatientRegisterDto NewPatient { get; set; } = new();

        [BindProperty]
        public PatientDataDto Patient { get; set; } = new();

        [BindProperty]
        public PatientStatusDto PatientStatusDto { get; set; } = new();

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public SelectList? DocumentTypes { get; set; }
        public SelectList? MaritalStatuses { get; set; }
        public SelectList? Genders { get; set; }
        public SelectList? LinkageTypes { get; set; }
        public SelectList? Relationships { get; set; }
        public List<PatientDataDto> Patients { get; set; } = new();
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
            {
                await LoadPageDataAsync();
                return Page();
            }

            var result = await _patientService.CreatePatient(NewPatient);

            if (result.Status)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToPage();
            }

            ErrorMessage = result.Message;
            await LoadPageDataAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadPageDataAsync();
                return Page();
            }

            var result = await _patientService.UpdatePatient(Patient);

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
            {
                await LoadPageDataAsync();
                return Page();
            }

            var result = await _patientService.UpdateStatusPatient(PatientStatusDto);

            if (result.Status)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToPage();
            }

            ErrorMessage = result.Message;
            await LoadPageDataAsync();
            return Page();
        }

        public async Task<JsonResult> OnGetLoadPatientAsync(int id)
        {
            var response = await _patientService.GetPatient(id);
            if (response.Status && response.Data != null)
            {
                return new JsonResult(response.Data);
            }
            return new JsonResult(new { error = true, message = response.Message });
        }
        #endregion

        #region Methods
        private async Task LoadPageDataAsync()
        {
            DocumentTypes = CreateSelectList.CreateCatalogSelectList(
                (await _catalogService.GetCatalogAsync(_apiSettings.Catalogs["documenttype"].GetAll!)).Data ?? []
            );

            MaritalStatuses = CreateSelectList.CreateCatalogSelectList(
                (await _catalogService.GetCatalogAsync(_apiSettings.Catalogs["maritalstatus"].GetAll!)).Data ?? []
            );

            Genders = CreateSelectList.CreateCatalogSelectList(
                (await _catalogService.GetCatalogAsync(_apiSettings.Catalogs["gender"].GetAll!)).Data ?? []
            );

            LinkageTypes = CreateSelectList.CreateCatalogSelectList(
                (await _catalogService.GetCatalogAsync(_apiSettings.Catalogs["linkagetype"].GetAll!)).Data ?? []
            );

            Relationships = CreateSelectList.CreateCatalogSelectList(
                (await _catalogService.GetCatalogAsync(_apiSettings.Catalogs["relationship"].GetAll!)).Data ?? []
            );

            Patients = (await _patientService.GetPatients()).Data!.OrderByDescending(p => p.DocumentNumber).ToList() ?? [];
        }
        #endregion
    }
}