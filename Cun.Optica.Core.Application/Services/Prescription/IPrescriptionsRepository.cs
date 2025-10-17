using Cun.Optica.Core.Application.DTOs;
using Cun.Optica.Core.Domain.Entities;

namespace Cun.Optica.Core.Application.Services.Invoice
{
    public interface IPrescriptionsRepository
    {
        Task<ApiResponse<string>> InsertPrescriptionAsync(PrescriptionRegisterDto prescriptionRegisterDto);
        Task<ApiResponse<List<PrescriptionDataDto>>> GetAllPrescriptionsByPatient(int IdPatient);
        Task<ApiResponse<List<PrescriptionDataDto>>> GetAllPrescriptions();
    }
}
