using Cun.Optica.Presentation.Web.Models.Prescription;
using Cun.Optica.Presentation.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Cun.Optica.Presentation.Web.Pages.Prescriptions
{
    public class IndexModel(IPrescriptionService prescriptionService, IInventoryService inventoryService, IPatientService patientService) : PageModel
    {
        #region Globals
        private readonly IPrescriptionService _prescriptionService = prescriptionService;
        private readonly IInventoryService _inventoryService = inventoryService;
        #endregion

        #region Properties
        [BindProperty]
        public PrescriptionRegisterDto Prescription { get; set; } = new();

        public List<PrescriptionDataDto> Prescriptions { get; set; } = [];

        public SelectList? LensTypes { get; set; }
        #endregion

        #region Methods Async
        public async Task<IActionResult> OnGetAsync()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Token")))
                return RedirectToPage("/Account/Login");

            Response.Headers.CacheControl = "no-cache, no-store, must-revalidate";
            Response.Headers.Pragma = "no-cache";
            Response.Headers.Expires = "0";

            Prescriptions = (await _prescriptionService.GetAllPrescriptions()).Data!.OrderByDescending(p => p.CreateDate).ToList() ?? [];
            LensTypes = new SelectList((await _inventoryService.GetLensType()).Data!.Where(g => g.Status).ToList() ?? [], "IdLensType", "Name");

            return Page();
        }

        public async Task<JsonResult> OnGetLoadDataPrescriptionAsync(int idPrescription)
        {
            var response = await _prescriptionService.GetAllPrescriptions();

            if (response.Status && response.Data != null)
            {
                var data = response.Data.FirstOrDefault(p => p.IdPrescription == idPrescription);
                return new JsonResult(data);
            }
            return new JsonResult(new { error = true, message = response.Message });
        }
        #endregion
    }
}
