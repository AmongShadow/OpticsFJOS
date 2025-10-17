using Cun.Optica.Presentation.Web.Models;
using Cun.Optica.Presentation.Web.Models.Inventory;
using Cun.Optica.Presentation.Web.Models.Invoice;
using Cun.Optica.Presentation.Web.Models.Patient;
using Cun.Optica.Presentation.Web.Services.Interfaces;
using Cun.Optica.Presentation.Web.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;

namespace Cun.Optica.Presentation.Web.Pages.Invoices
{
    public class InvoicesByPatientModel(IInvoiceService invoiceService, IInventoryService inventoryService,
        IPatientService patientService, IPrescriptionService prescriptionService,
        ICatalogService catalogService, IOptions<ApiSettings> apiSettings) : PageModel
    {
        #region Globals
        private readonly ApiSettings _apiSettings = apiSettings.Value;
        private readonly IInvoiceService _invoiceService = invoiceService;
        private readonly IInventoryService _inventoryService = inventoryService;
        private readonly IPatientService _patientService = patientService;
        private readonly IPrescriptionService _prescriptionservice = prescriptionService;
        private readonly ICatalogService _catalogService = catalogService;
        #endregion

        #region Properties
        [BindProperty]
        public InvoiceRegisterDto Invoice { get; set; } = new();

        [BindProperty]
        public PatientDataDto Patient { get; set; } = new();

        [BindProperty]
        public IFormFile? PaymentProof { get; set; }

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public List<InvoiceDataDto> Invoices { get; set; } = [];
        public List<LensTypeDto> LensTypesModel { get; set; } = [];
        public List<GlassesTypeDto> GlassesTypesModel { get; set; } = [];
        public SelectList? PaymentMethods { get; set; }
        public SelectList? Prescriptions { get; set; }
        public int? SelectedLensTypeId { get; set; }
        public bool IsLensTypeLocked { get; set; }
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

            if (PaymentProof != null && PaymentProof.Length > 0)
            {
                var acceptedTypes = new[] { ".jpg", ".jpeg", ".png" };
                var extension = Path.GetExtension(PaymentProof.FileName).ToLowerInvariant();

                if (!acceptedTypes.Contains(extension))
                {
                    ModelState.AddModelError("", "El comprobante debe ser una imagen válida (.jpg, .jpeg, .png).");
                    return Page();
                }

                using var memoryStream = new MemoryStream();
                await PaymentProof.CopyToAsync(memoryStream);
                var imageBytes = memoryStream.ToArray();
                Invoice.PaymentProofImage = Convert.ToBase64String(imageBytes);
                Invoice.ImageType = PaymentProof.ContentType;
            }

            var result = await _invoiceService.CreateInvoice(Invoice);

            if (result.Status)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToPage();
            }

            ErrorMessage = result.Message;
            await LoadPageDataAsync(Invoice.IdPatient);
            return Page();
        }

        public async Task<JsonResult> OnGetLoadDataInvoiceAsync(int idPatient, int idInvoice)
        {
            var response = await _invoiceService.GetInvoiceByPatient(idPatient);

            if (response.Status && response.Data != null)
            {
                var data = response.Data.FirstOrDefault(p => p.IdInvoice == idInvoice);
                return new JsonResult(data);
            }
            return new JsonResult(new { error = true, message = response.Message });
        }

        public async Task<JsonResult> OnGetLensTypeAsync(int idPatient, int idPrescription)
        {
            var response = await _prescriptionservice.GetPrescriptionsByPatient(idPatient);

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
            Invoices = (await _invoiceService.GetInvoiceByPatient(idPatient)).Data!.OrderByDescending(p => p.CreateDate).ToList() ?? [];

            var allLensTypes = (await _inventoryService.GetLensType()).Data ?? [];
            LensTypesModel = [.. allLensTypes
                .Select(l => {
                    l.Name = l.Status ? l.Name : $"{l.Name} (Inactivo)";
                    return l;
                })];

            var allGlassesTypes = (await _inventoryService.GetGlassesType()).Data ?? [];
            GlassesTypesModel = [.. allGlassesTypes
                .Select(g => {
                    g.Name = g.Status ? g.Name : $"{g.Name} (Inactivo)";
                    return g;
                })];

            PaymentMethods = CreateSelectList.CreateCatalogSelectList(
                (await _catalogService.GetCatalogAsync(_apiSettings.Catalogs["paymentmethod"].GetAll!)).Data ?? []
            );

            Prescriptions = new SelectList(
                (await _prescriptionservice.GetPrescriptionsByPatient(idPatient)).Data ?? [],
                "IdPrescription", "ResumenPrescripcion"
            );

            Patient = (await _patientService.GetPatient(idPatient)).Data!;
        }
        #endregion
    }
}
