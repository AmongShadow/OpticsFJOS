using Cun.Optica.Core.Application.DTOs;

namespace Cun.Optica.Core.Application.Services.Pacient
{
    public interface IPatientsRepository
    {
        Task<ApiResponse<string>> InsertPatientAsync(PatientRegisterDto patientDataDto);
        Task<ApiResponse<string>> UpdatePatientDataAsync(PatientDataDto patientDataDto);
        Task<ApiResponse<string>> UpdateStatusPatientAsync(PatientStatusDto patientStatusDto);
        Task<ApiResponse<PatientDataDto>> GetPatientByDocumentAsync(string NumberDocument);
        Task<ApiResponse<PatientDataDto>> GetPatientByIdAsync(int IdPatient);
        Task<ApiResponse<List<PatientDataDto>>> GetAllPatientsAsync();
    }
}
