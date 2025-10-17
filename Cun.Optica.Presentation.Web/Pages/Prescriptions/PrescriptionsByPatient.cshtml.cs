using Cun.Optica.Presentation.Web.Models;
using Cun.Optica.Presentation.Web.Models.Patient;
using Cun.Optica.Presentation.Web.Models.Prescription;
using Cun.Optica.Presentation.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Cun.Optica.Presentation.Web.Pages.Prescriptions
{
    public class PrescriptionsByPatientModel(IPrescriptionService prescriptionService, IInventoryService inventoryService, IPatientService patientService) : PageModel
    {
        #region Globals
        private readonly IPrescriptionService _prescriptionService = prescriptionService;
        private readonly IInventoryService _inventoryService = inventoryService;
        private readonly IPatientService _patientService = patientService;
        #endregion

        #region Properties
        [BindProperty]
        public PrescriptionRegisterDto Prescription { get; set; } = new();

        [BindProperty]
        public PatientDataDto Patient { get; set; } = new();

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public List<PrescriptionDataDto> Prescriptions { get; set; } = [];
        public SelectList? LensTypes { get; set; }
        #endregion

        #region Methods Async
        public async Task<IActionResult> OnGetAsync(int idPatient)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Token")))
                return RedirectToPage("/Account/Login");

            Response.Headers.CacheControl = "no-cache, no-store, must-revalidate";
            Response.Headers.Pragma = "no-cache";
            Response.Headers.Expires = "0";

            await LoadPageDataAsync(idPatient);
            return Page();
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var result = await _prescriptionService.CreatePrescription(Prescription);

            if (result.Status)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToPage();
            }

            ErrorMessage = result.Message;
            await LoadPageDataAsync(Prescription.IdPatient);
            return Page();
        }

        public async Task<JsonResult> OnGetLoadDataPrescriptionAsync(int idPatient, int idPrescription)
        {
            var response = await _prescriptionService.GetPrescriptionsByPatient(idPatient);

            if (response.Status && response.Data != null)
            {
                var data = response.Data.FirstOrDefault(p => p.IdPrescription == idPrescription);
                return new JsonResult(data);
            }
            return new JsonResult(new { error = true, message = response.Message });
        }
        #endregion

        #region Methods
        private async Task LoadPageDataAsync(int idPatient)
        {
            Prescriptions = (await _prescriptionService.GetPrescriptionsByPatient(idPatient)).Data!.OrderByDescending(p => p.CreateDate).ToList() ?? [];
            
            var allLensTypes = (await _inventoryService.GetLensType()).Data ?? [];

            var lensTypesWithLabel = allLensTypes
                .Select(l => new {
                    Id = l.IdLensType,
                    Name = l.Status ? l.Name : $"{l.Name} (Inactivo)"
                })
                .ToList();

            LensTypes = new SelectList(lensTypesWithLabel, "Id", "Name");

            Patient = (await _patientService.GetPatient(idPatient)).Data!;
        }
        #endregion
    }
}
