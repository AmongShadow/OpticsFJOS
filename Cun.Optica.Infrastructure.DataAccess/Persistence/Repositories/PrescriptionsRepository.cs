using Cun.Optica.Core.Application.Const;
using Cun.Optica.Core.Application.DTOs;
using Cun.Optica.Core.Application.Services.Invoice;
using Cun.Optica.Core.Application.Services.Pacient;
using Cun.Optica.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cun.Optica.Infrastructure.DataAccess.Persistence.Repositories
{
    public class PrescriptionsRepository(OpticsDbContext context, IPatientsRepository patientsRepository) : IPrescriptionsRepository
    {
        #region Globals
        private readonly OpticsDbContext _context = context;
        private readonly IPatientsRepository _petientsRepository = patientsRepository;
        #endregion

        #region Methods Async
        public async Task<ApiResponse<string>> InsertPrescriptionAsync(PrescriptionRegisterDto prescriptionRegisterDto)
        {
            var getPatient = await _petientsRepository.GetPatientByIdAsync(prescriptionRegisterDto.IdPatient);
            if (getPatient == null) return new ApiResponse<string>(false, ApplicationConst.PatientNotFound);

            var newPrescription = new Prescriptions
            {
                IdPatient = prescriptionRegisterDto.IdPatient,
                RightEyeSphereFar = prescriptionRegisterDto.RightEyeSphereFar,
                LeftEyeSphereFar = prescriptionRegisterDto.LeftEyeSphereFar,
                RightEyeCylinderFar = prescriptionRegisterDto.RightEyeCylinderFar,
                LeftEyeCylinderFar = prescriptionRegisterDto.LeftEyeCylinderFar,
                RightEyeAxisFar = prescriptionRegisterDto.RightEyeAxisFar,
                LeftEyeAxisFar = prescriptionRegisterDto.LeftEyeAxisFar,
                RightEyeVisualAcuityFar = prescriptionRegisterDto.RightEyeVisualAcuityFar,
                LeftEyeVisualAcuityFar = prescriptionRegisterDto.LeftEyeVisualAcuityFar,
                RightEyeSphereNear = prescriptionRegisterDto.RightEyeSphereNear,
                LeftEyeSphereNear = prescriptionRegisterDto.LeftEyeSphereNear,
                RightEyeCylinderNear = prescriptionRegisterDto.RightEyeCylinderNear,
                LeftEyeCylinderNear = prescriptionRegisterDto.LeftEyeCylinderNear,
                RightEyeAxisNear = prescriptionRegisterDto.RightEyeAxisNear,
                LeftEyeAxisNear = prescriptionRegisterDto.LeftEyeAxisNear,
                RightEyeVisualAcuityNear = prescriptionRegisterDto.RightEyeVisualAcuityNear,
                LeftEyeVisualAcuityNear = prescriptionRegisterDto.LeftEyeVisualAcuityNear,
                Diagnosis = prescriptionRegisterDto.Diagnosis,
                Observations = prescriptionRegisterDto.Observations,
                IdLensType = prescriptionRegisterDto.IdLensType,
                CreatedBy = prescriptionRegisterDto.CreatedBy,
                CreateDate = DateTime.Now
            };

            _context.Prescriptions.Add(newPrescription);

            await _context.SaveChangesAsync();

            return new ApiResponse<string>(true, ApplicationConst.PrescriptionSuccess);
        }

        public async Task<ApiResponse<List<PrescriptionDataDto>>> GetAllPrescriptionsByPatient(int IdPatient)
        {
            var getPrescriptions = await FindAllPrescriptionsByUser(IdPatient);
            if (getPrescriptions == null) return new ApiResponse<List<PrescriptionDataDto>>(false, ApplicationConst.PrescriptionNotFound);

            var prescriptionsList = new List<PrescriptionDataDto>();

            foreach (var item in getPrescriptions!)
            {
                var prescription = new PrescriptionDataDto
                {
                    IdPrescription = item.IdPrescription,
                    FirstName = item.Patients!.Users!.FirstName,
                    LastName = item.Patients!.Users!.LastName,
                    DocumentType = item.Patients!.Users!.DocumentTypes!.Name,
                    DocumentNumber = item.Patients!.Users!.DocumentNumber,
                    BirthDate = item.Patients!.BirthDate,
                    Age = item.Patients!.Age,
                    Gender = item.Patients!.Genders!.Name,
                    Address = item.Patients!.Address,
                    Phone = item.Patients!.Phone,
                    Email = item.Patients!.Users?.Email,
                    ResponsibleName = item.Patients!.ResponsibleName,
                    ResponsiblePhone = item.Patients!.ResponsiblePhone,
                    RightEyeSphereFar = item.RightEyeSphereFar,
                    LeftEyeSphereFar = item.LeftEyeSphereFar,
                    RightEyeCylinderFar = item.RightEyeCylinderFar,
                    LeftEyeCylinderFar = item.LeftEyeCylinderFar,
                    RightEyeAxisFar = item.RightEyeAxisFar,
                    LeftEyeAxisFar = item.LeftEyeAxisFar,
                    RightEyeVisualAcuityFar = item.RightEyeVisualAcuityFar,
                    LeftEyeVisualAcuityFar = item.LeftEyeVisualAcuityFar,
                    RightEyeSphereNear = item.RightEyeSphereNear,
                    LeftEyeSphereNear = item.LeftEyeSphereNear,
                    RightEyeCylinderNear = item.RightEyeCylinderNear,
                    LeftEyeCylinderNear = item.LeftEyeCylinderNear,
                    RightEyeAxisNear = item.RightEyeAxisNear,
                    LeftEyeAxisNear = item.LeftEyeAxisNear,
                    RightEyeVisualAcuityNear = item.RightEyeVisualAcuityNear,
                    LeftEyeVisualAcuityNear = item.LeftEyeVisualAcuityNear,
                    Diagnosis = item.Diagnosis,
                    Observations = item.Observations,
                    IdLensType = item.IdLensType,
                    CreatedBy = $"Dr(a). {item.Users!.FirstName} {item.Users!.LastName}",
                    CreateDate = item.CreateDate
                };

                prescriptionsList.Add(prescription);
            }

            return new ApiResponse<List<PrescriptionDataDto>>(true, ApplicationConst.Empty, prescriptionsList);
        }

        public async Task<ApiResponse<List<PrescriptionDataDto>>> GetAllPrescriptions()
        {
            var getPrescriptions = await FindAllPrescriptions();
            if (getPrescriptions == null) return new ApiResponse<List<PrescriptionDataDto>>(false, ApplicationConst.PrescriptionNotData);

            var prescriptionsList = new List<PrescriptionDataDto>();

            foreach (var item in getPrescriptions!)
            {
                var prescription = new PrescriptionDataDto
                {
                    IdPrescription = item.IdPrescription,
                    FirstName = item.Patients!.Users!.FirstName,
                    LastName = item.Patients!.Users!.LastName,
                    DocumentType = item.Patients!.Users!.DocumentTypes!.Name,
                    DocumentNumber = item.Patients!.Users!.DocumentNumber,
                    BirthDate = item.Patients!.BirthDate,
                    Age = item.Patients!.Age,
                    Gender = item.Patients!.Genders!.Name,
                    Address = item.Patients!.Address,
                    Phone = item.Patients!.Phone,
                    Email = item.Patients!.Users?.Email,
                    ResponsibleName = item.Patients!.ResponsibleName,
                    ResponsiblePhone = item.Patients!.ResponsiblePhone,
                    RightEyeSphereFar = item.RightEyeSphereFar,
                    LeftEyeSphereFar = item.LeftEyeSphereFar,
                    RightEyeCylinderFar = item.RightEyeCylinderFar,
                    LeftEyeCylinderFar = item.LeftEyeCylinderFar,
                    RightEyeAxisFar = item.RightEyeAxisFar,
                    LeftEyeAxisFar = item.LeftEyeAxisFar,
                    RightEyeVisualAcuityFar = item.RightEyeVisualAcuityFar,
                    LeftEyeVisualAcuityFar = item.LeftEyeVisualAcuityFar,
                    RightEyeSphereNear = item.RightEyeSphereNear,
                    LeftEyeSphereNear = item.LeftEyeSphereNear,
                    RightEyeCylinderNear = item.RightEyeCylinderNear,
                    LeftEyeCylinderNear = item.LeftEyeCylinderNear,
                    RightEyeAxisNear = item.RightEyeAxisNear,
                    LeftEyeAxisNear = item.LeftEyeAxisNear,
                    RightEyeVisualAcuityNear = item.RightEyeVisualAcuityNear,
                    LeftEyeVisualAcuityNear = item.LeftEyeVisualAcuityNear,
                    Diagnosis = item.Diagnosis,
                    Observations = item.Observations,
                    IdLensType = item.IdLensType,
                    CreatedBy = $"Dr(a). {item.Users!.FirstName} {item.Users!.LastName}",
                    CreateDate = item.CreateDate
                };

                prescriptionsList.Add(prescription);
            }

            return new ApiResponse<List<PrescriptionDataDto>>(true, ApplicationConst.Empty, prescriptionsList);
        }
        #endregion

        #region Consults Db
        private async Task<List<Prescriptions>> FindAllPrescriptionsByUser(int IdPatient)
            => await _context.Prescriptions
                .Include(pa => pa.Patients)
                .Include(u => u.Patients!.Users)
                .Include(p => p.Patients!.Users!.Profiles)
                .Include(td => td.Patients!.Users!.DocumentTypes)
                .Include(g => g.Patients!.Genders)
                .Include(u => u.Users)
            .Where(p => p.IdPatient == IdPatient).ToListAsync();

        private async Task<List<Prescriptions>> FindAllPrescriptions()
            => await _context.Prescriptions
                .Include(pa => pa.Patients)
                .Include(u => u.Patients!.Users)
                .Include(p => p.Patients!.Users!.Profiles)
                .Include(td => td.Patients!.Users!.DocumentTypes)
                .Include(g => g.Patients!.Genders)
                .Include(u => u.Users)
            .ToListAsync();
        #endregion
    }
}
