using Cun.Optica.Core.Application.DTOs;
using Cun.Optica.Core.Domain.Entities;

namespace Cun.Optica.Core.Application.Services.Invoice
{
    public class PrescriptionsService(IPrescriptionsRepository prescriptionsRepository) : IPrescriptionsService
    {
        #region Globals
        private readonly IPrescriptionsRepository _prescriptionsRepository = prescriptionsRepository;
        #endregion

        #region Methods Async
        public async Task<ApiResponse<string>> InsertPrescriptionAsync(PrescriptionRegisterDto prescriptionRegisterDto)
            => await _prescriptionsRepository.InsertPrescriptionAsync(prescriptionRegisterDto);
        public async Task<ApiResponse<List<PrescriptionDataDto>>> GetAllPrescriptionsByPatient(int IdPatient)
            => await _prescriptionsRepository.GetAllPrescriptionsByPatient(IdPatient);
        public async Task<ApiResponse<List<PrescriptionDataDto>>> GetAllPrescriptions()
            => await _prescriptionsRepository.GetAllPrescriptions();
        #endregion
    }
}
