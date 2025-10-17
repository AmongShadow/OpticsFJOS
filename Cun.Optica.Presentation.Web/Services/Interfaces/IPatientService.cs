using Cun.Optica.Presentation.Web.Models;
using Cun.Optica.Presentation.Web.Models.Patient;

namespace Cun.Optica.Presentation.Web.Services.Interfaces
{
    public interface IPatientService
    {
        Task<ApiResponse<List<PatientDataDto>>> GetPatients();
        Task<ApiResponse<string>> CreatePatient(PatientRegisterDto patientRegisterDto);
        Task<ApiResponse<PatientDataDto>> GetPatient(int idPatient);
        Task<ApiResponse<PatientDataDto>> UpdatePatient(PatientDataDto patientDataDto);
        Task<ApiResponse<PatientDataDto>> UpdateStatusPatient(PatientStatusDto patientStatusDto);
    }
}
