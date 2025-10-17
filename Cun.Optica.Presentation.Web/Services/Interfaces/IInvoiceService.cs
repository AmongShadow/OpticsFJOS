using Cun.Optica.Presentation.Web.Models;
using Cun.Optica.Presentation.Web.Models.Invoice;

namespace Cun.Optica.Presentation.Web.Services.Interfaces
{
    public interface IInvoiceService
    {
        Task<ApiResponse<List<InvoiceDataDto>>> GetInvoices();
        Task<ApiResponse<string>> CreateInvoice(InvoiceRegisterDto invoiceRegisterDto);
        Task<ApiResponse<List<InvoiceDataDto>>> GetInvoiceByPatient(int idPatient);
    }
}
