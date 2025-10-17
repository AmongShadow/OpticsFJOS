using Cun.Optica.Core.Application.DTOs;

namespace Cun.Optica.Core.Application.Services.Invoice
{
    public class InvoiceService(IInvoiceRepository invoiceRepository) : IInvoiceService
    {
        #region Globals
        private readonly IInvoiceRepository _invoiceRepository = invoiceRepository;
        #endregion

        #region Methods Async
        public async Task<ApiResponse<string>> InsertInvoiceAsync(InvoiceRegisterDto invoiceRegisterDto)
            => await _invoiceRepository.InsertInvoiceAsync(invoiceRegisterDto);
        public async Task<ApiResponse<List<InvoiceDataDto>>> GetAllInvoiceByPatientAsync(int idPatient)
            => await _invoiceRepository.GetAllInvoiceByPatientAsync(idPatient);
        public async Task<ApiResponse<List<InvoiceDataDto>>> GetAllInvoicesAsync()
            => await _invoiceRepository.GetAllInvoicesAsync();
        #endregion
    }
}
