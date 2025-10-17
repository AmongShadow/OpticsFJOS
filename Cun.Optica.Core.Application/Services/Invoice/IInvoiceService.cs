using Cun.Optica.Core.Application.DTOs;

namespace Cun.Optica.Core.Application.Services.Invoice
{
    public interface IInvoiceService
    {
        Task<ApiResponse<string>> InsertInvoiceAsync(InvoiceRegisterDto invoiceRegisterDto);
        Task<ApiResponse<List<InvoiceDataDto>>> GetAllInvoiceByPatientAsync(int idPatient);
        Task<ApiResponse<List<InvoiceDataDto>>> GetAllInvoicesAsync();
    }
}
