using Cun.Optica.Core.Application.Const;
using Cun.Optica.Core.Application.DTOs;
using Cun.Optica.Core.Application.Services.Pacient;
using Cun.Optica.Core.Application.Services.User;
using Cun.Optica.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cun.Optica.Infrastructure.DataAccess.Persistence.Repositories
{
    public class PatientsRepository(OpticsDbContext context, IUsersRepository usersRepository) : IPatientsRepository
    {
        #region Globals
        private readonly OpticsDbContext _context = context;
        private readonly IUsersRepository _usersRepository = usersRepository;
        #endregion
        
        #region Methods Async
        public async Task<ApiResponse<string>> InsertPatientAsync(PatientRegisterDto patientDataDto)
        {
            var getPatient = await _usersRepository.InsertUserAsync(patientDataDto);
            if (!getPatient.Status) return new ApiResponse<string>(false, getPatient.Message);

            var newPatient = new Patients()
            {
                Age = patientDataDto.Age,
                Eps = patientDataDto.Eps,
                Phone = patientDataDto.Phone,
                Address = patientDataDto.Address,
                IdUser = Guid.Parse(getPatient.Data!),
                BirthDate = patientDataDto.BirthDate,
                IdGender = patientDataDto.IdGender,
                IdMaritalStatus= patientDataDto.IdMaritalStatus,
                Occupation = patientDataDto.Occupation,
                CompanionName = patientDataDto.CompanionName,
                CompanionPhone = patientDataDto.CompanionPhone,
                ResponsibleName = patientDataDto.ResponsibleName,
                ResponsiblePhone = patientDataDto.ResponsiblePhone,
                IdResponsibleRelationship = patientDataDto.IdResponsibleRelationship,
                IdLinkageType = patientDataDto.IdLinkageType,
                CreateDate = DateTime.Now
            };

            _context.Patients.Add(newPatient);
            await _context.SaveChangesAsync();

            return new ApiResponse<string>(true, ApplicationConst.PatientSuccess);
        }

        public async Task<ApiResponse<string>> UpdatePatientDataAsync(PatientDataDto patientDataDto)
        {
            var getPatient = await FindPatientByDocument(patientDataDto.DocumentNumber!);
            if (getPatient == null) return new ApiResponse<string>(false, ApplicationConst.PatientNotFound);

            getPatient.Users!.FirstName = patientDataDto.FirstName!;
            getPatient.Users!.LastName = patientDataDto.LastName!;
            getPatient.Users!.Email = patientDataDto.Email!;
            getPatient.Users!.ModifyDate = DateTime.Now;
            getPatient.Age = patientDataDto.Age;
            getPatient.Eps = patientDataDto.Eps;
            getPatient.Phone = patientDataDto.Phone;
            getPatient.Address = patientDataDto.Address;
            getPatient.BirthDate = patientDataDto.BirthDate;
            getPatient.IdGender = patientDataDto.IdGender;
            getPatient.IdMaritalStatus = patientDataDto.IdMaritalStatus;
            getPatient.Occupation = patientDataDto.Occupation;
            getPatient.CompanionName = patientDataDto.CompanionName;
            getPatient.CompanionPhone = patientDataDto.CompanionPhone;
            getPatient.ResponsibleName = patientDataDto.ResponsibleName;
            getPatient.ResponsiblePhone = patientDataDto.ResponsiblePhone;
            getPatient.IdResponsibleRelationship = patientDataDto.IdResponsibleRelationship;
            getPatient.IdLinkageType = patientDataDto.IdLinkageType;
            getPatient.ModifyDate = DateTime.Now;

            await _context.SaveChangesAsync();
            return new ApiResponse<string>(true, ApplicationConst.PatientUpdate);
        }

        public async Task<ApiResponse<string>> UpdateStatusPatientAsync(PatientStatusDto patientStatusDto)
        {
            var getPatient = await FindPatientById(patientStatusDto.IdPatient);
            if (getPatient == null) return new ApiResponse<string>(false, ApplicationConst.PatientNotFound);

            getPatient.Users!.Status = patientStatusDto.Status;
            getPatient.Users!.ModifyDate = DateTime.Now;
            getPatient.ModifyDate = DateTime.Now;

            await _context.SaveChangesAsync();
            return new ApiResponse<string>(true, ApplicationConst.PatientUpdateStatus);
        }

        public async Task<ApiResponse<PatientDataDto>> GetPatientByDocumentAsync(string NumberDocument)
        {
            var getPatient = await FindPatientByDocument(NumberDocument);
            if (getPatient == null) return new ApiResponse<PatientDataDto>(false, ApplicationConst.PatientNotFound);

            var patient = new PatientDataDto()
            {
                IdPatient = getPatient.IdPatient,
                IdDocumentType = getPatient.Users!.IdDocumentType,
                DocumentType = getPatient.Users!.DocumentTypes!.Name,
                DocumentNumber = getPatient.Users!.DocumentNumber,
                FirstName = getPatient.Users!.FirstName,
                LastName = getPatient.Users!.LastName,
                Age = getPatient.Age,
                Eps = getPatient.Eps,
                Phone = getPatient.Phone,
                Address = getPatient.Address,
                Email = getPatient.Users!.Email,
                BirthDate = getPatient.BirthDate,
                IdGender = getPatient.IdGender,
                Gender = getPatient.Genders!.Name,
                IdMaritalStatus = getPatient.IdMaritalStatus,
                MaritalStatus = getPatient.MaritalStatuses!.Name,
                Occupation = getPatient.Occupation,
                CompanionName = getPatient.CompanionName,
                CompanionPhone = getPatient.CompanionPhone,
                ResponsibleName = getPatient.ResponsibleName,
                ResponsiblePhone = getPatient.ResponsiblePhone,
                IdResponsibleRelationship = getPatient.IdResponsibleRelationship,
                ResponsibleRelationship = getPatient.Relationships!.Name,
                IdLinkageType = getPatient.IdLinkageType,
                LinkageType = getPatient.LinkageTypes!.Name,
                Status = getPatient.Users!.Status
            };

            return new ApiResponse<PatientDataDto>(true, ApplicationConst.Empty, patient);
        }

        public async Task<ApiResponse<PatientDataDto>> GetPatientByIdAsync(int IdPatient)
        {
            var getPatient = await FindPatientById(IdPatient);
            if (getPatient == null) return new ApiResponse<PatientDataDto>(false, ApplicationConst.PatientNotFound);

            var patient = new PatientDataDto()
            {
                IdPatient = getPatient.IdPatient,
                IdDocumentType = getPatient.Users!.IdDocumentType,
                DocumentType = getPatient.Users!.DocumentTypes!.Name,
                DocumentNumber = getPatient.Users!.DocumentNumber,
                FirstName = getPatient.Users!.FirstName,
                LastName = getPatient.Users!.LastName,
                Age = getPatient.Age,
                Eps = getPatient.Eps,
                Phone = getPatient.Phone,
                Address = getPatient.Address,
                Email = getPatient.Users!.Email,
                BirthDate = getPatient.BirthDate,
                IdGender = getPatient.IdGender,
                Gender = getPatient.Genders!.Name,
                IdMaritalStatus = getPatient.IdMaritalStatus,
                MaritalStatus = getPatient.MaritalStatuses!.Name,
                Occupation = getPatient.Occupation,
                CompanionName = getPatient.CompanionName,
                CompanionPhone = getPatient.CompanionPhone,
                ResponsibleName = getPatient.ResponsibleName,
                ResponsiblePhone = getPatient.ResponsiblePhone,
                IdResponsibleRelationship = getPatient.IdResponsibleRelationship,
                ResponsibleRelationship = getPatient.Relationships!.Name,
                IdLinkageType = getPatient.IdLinkageType,
                LinkageType = getPatient.LinkageTypes!.Name,
                Status = getPatient.Users!.Status
            };

            return new ApiResponse<PatientDataDto>(true, ApplicationConst.Empty, patient);
        }

        public async Task<ApiResponse<List<PatientDataDto>>> GetAllPatientsAsync()
        {
            var getPatient = await GetAllPatients();
            if (getPatient == null) return new ApiResponse<List<PatientDataDto>>(false, ApplicationConst.UsersNotData);

            var patients = new List<PatientDataDto>();

            foreach (var item in getPatient!)
            {
                var patient = new PatientDataDto()
                {
                    IdPatient = item.IdPatient,
                    IdDocumentType = item.Users!.IdDocumentType,
                    DocumentType = item.Users!.DocumentTypes!.Name,
                    DocumentNumber = item.Users!.DocumentNumber,
                    FirstName = item.Users!.FirstName,
                    LastName = item.Users!.LastName,
                    Age = item.Age,
                    Eps = item.Eps,
                    Phone = item.Phone,
                    Address = item.Address,
                    Email = item.Users!.Email,
                    BirthDate = item.BirthDate,
                    IdGender = item.IdGender,
                    Gender = item.Genders!.Name,
                    IdMaritalStatus = item.IdMaritalStatus,
                    MaritalStatus = item.MaritalStatuses!.Name,
                    Occupation = item.Occupation,
                    CompanionName = item.CompanionName,
                    CompanionPhone = item.CompanionPhone,
                    ResponsibleName = item.ResponsibleName,
                    ResponsiblePhone = item.ResponsiblePhone,
                    IdResponsibleRelationship = item.IdResponsibleRelationship,
                    ResponsibleRelationship = item.Relationships!.Name,
                    IdLinkageType = item.IdLinkageType,
                    LinkageType = item.LinkageTypes!.Name,
                    Status = item.Users!.Status
                };

                patients.Add(patient);
            }

            return new ApiResponse<List<PatientDataDto>>(true, ApplicationConst.Empty, patients);
        }
        #endregion

        #region Consults DB
        private async Task<Patients?> FindPatientByDocument(string NumberDocument)
            => await _context.Patients
                .Include(u => u.Users)
                .Include(p => p.Users!.Profiles)
                .Include(td => td.Users!.DocumentTypes)
                .Include(g => g.Genders)
                .Include(ms => ms.MaritalStatuses)
                .Include(lt => lt.LinkageTypes)
                .Include(r => r.Relationships)
            .FirstOrDefaultAsync(p => p.Users!.DocumentNumber == NumberDocument);

        private async Task<Patients?> FindPatientById(int IdPatient)
            => await _context.Patients
                .Include(u => u.Users)
                .Include(p => p.Users!.Profiles)
                .Include(td => td.Users!.DocumentTypes)
                .Include(g => g.Genders)
                .Include(ms => ms.MaritalStatuses)
                .Include(lt => lt.LinkageTypes)
                .Include(r => r.Relationships)
            .FirstOrDefaultAsync(p => p.IdPatient == IdPatient);

        private async Task<List<Patients>> GetAllPatients()
            => await _context.Patients
                .Include(u => u.Users)
                .Include(p => p.Users!.Profiles)
                .Include(td => td.Users!.DocumentTypes)
                .Include(g => g.Genders)
                .Include(ms => ms.MaritalStatuses)
                .Include(lt => lt.LinkageTypes)
                .Include(r => r.Relationships)
            .ToListAsync();
        #endregion
    }
}
