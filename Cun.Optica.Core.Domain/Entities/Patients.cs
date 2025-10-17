using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cun.Optica.Core.Domain.Entities
{
    public class Patients
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdPatient { get; set; }
        public int Age { get; set; }

        [MaxLength(100)]
        public string? Eps { get; set; }

        [MaxLength(50)]
        public string? Phone { get; set; }

        [MaxLength(255)]
        public string? Address { get; set; }
        public Guid IdUser { get; set; }
        public DateTime? BirthDate { get; set; }
        public int IdGender { get; set; }
        public int IdMaritalStatus { get; set; }

        [MaxLength(100)]
        public string? Occupation { get; set; }

        [MaxLength(100)]
        public string? CompanionName { get; set; }

        [MaxLength(50)]
        public string? CompanionPhone { get; set; }

        [MaxLength(100)]
        public string? ResponsibleName { get; set; }

        [MaxLength(50)]
        public string? ResponsiblePhone { get; set; }
        public int IdResponsibleRelationship { get; set; }
        public int IdLinkageType { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? ModifyDate { get; set; }

        public virtual Users? Users { get; set; }
        public virtual Genders? Genders { get; set; }
        public virtual MaritalStatuses? MaritalStatuses { get; set; }
        public virtual LinkageTypes? LinkageTypes { get; set; }
        public virtual Relationships? Relationships { get; set; }
    }
}
