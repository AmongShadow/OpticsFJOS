using Cun.Optica.Presentation.Web.Models.Account;

namespace Cun.Optica.Presentation.Web.Models.Patient
{
    public class PatientDataDto : UserDataDto
    {
        public int IdPatient { get; set; }
        public int Age { get; set; }
        public string? Eps { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public DateTime? BirthDate { get; set; }
        public int IdGender { get; set; }
        public string? Gender { get; set; }
        public int IdMaritalStatus { get; set; }
        public string? MaritalStatus { get; set; }
        public string? Occupation { get; set; }
        public string? CompanionName { get; set; }
        public string? CompanionPhone { get; set; }
        public string? ResponsibleName { get; set; }
        public string? ResponsiblePhone { get; set; }
        public int IdResponsibleRelationship { get; set; }
        public string? ResponsibleRelationship { get; set; }
        public int IdLinkageType { get; set; }
        public string? LinkageType { get; set; }
    }
}
