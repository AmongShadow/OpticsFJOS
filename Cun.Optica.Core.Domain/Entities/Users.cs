using System.ComponentModel.DataAnnotations;

namespace Cun.Optica.Core.Domain.Entities
{
    public class Users
    {
        [Key]
        public Guid IdUser { get; set; }
        public int IdDocumentType { get; set; }

        [MaxLength(50)]
        public required string DocumentNumber { get; set; }

        [MaxLength(100)]
        public required string FirstName { get; set; }

        [MaxLength(100)]
        public required string LastName { get; set; }

        [MaxLength(100)]
        public required string Email { get; set; }

        [MaxLength(500)]
        public required string Password { get; set; }
        public int Profile { get; set; }
        public bool Status { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? ModifyDate { get; set; }

        public virtual Profiles? Profiles { get; set; }
        public virtual DocumentTypes? DocumentTypes { get; set; }
    }
}
