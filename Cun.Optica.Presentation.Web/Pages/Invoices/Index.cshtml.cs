using Cun.Optica.Presentation.Web.Models.Invoice;
using Cun.Optica.Presentation.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cun.Optica.Presentation.Web.Pages.Invoices
{
    public class IndexModel(IInvoiceService invoiceService) : PageModel
    {
        #region Globals
        private readonly IInvoiceService _invoiceService = invoiceService;
        #endregion

        #region Properties
        [BindProperty]
        public IFormFile? PaymentProof { get; set; }

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public List<InvoiceDataDto> Invoices { get; set; } = [];
        #endregion

        #region Methods Async
        public async Task<IActionResult> OnGetAsync()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Token")))
                return RedirectToPage("/Account/Login");

            Response.Headers.CacheControl = "no-cache, no-store, must-revalidate";
            Response.Headers.Pragma = "no-cache";
            Response.Headers.Expires = "0";

            Invoices = (await _invoiceService.GetInvoices()).Data!.OrderByDescending(p => p.CreateDate).ToList() ?? [];

            return Page();
        }

        public async Task<JsonResult> OnGetLoadDataInvoicenAsync(int idPatient, int idInvoice)
        {
            var response = await _invoiceService.GetInvoiceByPatient(idPatient);

            if (response.Status && response.Data != null)
            {
                var data = response.Data.FirstOrDefault(p => p.IdInvoice == idInvoice);
                return new JsonResult(data);
            }
            return new JsonResult(new { error = true, message = response.Message });
        }
        #endregion
    }
}
