using Cun.Optica.Presentation.Web.Models;
using Cun.Optica.Presentation.Web.Models.Prescription;

namespace Cun.Optica.Presentation.Web.Services.Interfaces
{
    public interface IPrescriptionService
    {
        Task<ApiResponse<List<PrescriptionDataDto>>> GetPrescriptionsByPatient(int idPatient);
        Task<ApiResponse<List<PrescriptionDataDto>>> GetAllPrescriptions();
        Task<ApiResponse<string>> CreatePrescription(PrescriptionRegisterDto prescriptionRegisterDto);
    }
}
