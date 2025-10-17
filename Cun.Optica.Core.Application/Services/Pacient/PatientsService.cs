using Cun.Optica.Core.Application.DTOs;

namespace Cun.Optica.Core.Application.Services.Pacient
{
    public class PatientsService(IPatientsRepository patientsRepository) : IPatientsService
    {
        #region Globals
        private readonly IPatientsRepository _patientsRepository = patientsRepository;
        #endregion

        #region Methods Async
        public async Task<ApiResponse<string>> InsertPatientAsync(PatientRegisterDto patientDataDto)
            => await _patientsRepository.InsertPatientAsync(patientDataDto);
        
        public async Task<ApiResponse<string>> UpdatePatientDataAsync(PatientDataDto patientDataDto)
            => await _patientsRepository.UpdatePatientDataAsync(patientDataDto);
        
        public async Task<ApiResponse<string>> UpdateStatusPatientAsync(PatientStatusDto patientStatusDto)
            => await _patientsRepository.UpdateStatusPatientAsync(patientStatusDto);

        public async Task<ApiResponse<PatientDataDto>> GetPatientByDocumentAsync(string NumberDocument)
            => await _patientsRepository.GetPatientByDocumentAsync(NumberDocument);

        public async Task<ApiResponse<PatientDataDto>> GetPatientByIdAsync(int IdPatient)
            => await _patientsRepository.GetPatientByIdAsync(IdPatient);

        public async Task<ApiResponse<List<PatientDataDto>>> GetAllPatientsAsync()
            => await _patientsRepository.GetAllPatientsAsync();
        #endregion
    }
}
