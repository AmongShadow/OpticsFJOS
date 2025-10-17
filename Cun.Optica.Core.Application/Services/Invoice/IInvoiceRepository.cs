using Cun.Optica.Core.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cun.Optica.Core.Application.Services.Invoice
{
    public interface IInvoiceRepository
    {
        Task<ApiResponse<string>> InsertInvoiceAsync(InvoiceRegisterDto invoiceRegisterDto);
        Task<ApiResponse<List<InvoiceDataDto>>> GetAllInvoiceByPatientAsync(int idPatient);
        Task<ApiResponse<List<InvoiceDataDto>>> GetAllInvoicesAsync();
    }
}
