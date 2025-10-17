using System.ComponentModel.DataAnnotations;

namespace Cun.Optica.Core.Application.DTOs
{
    public class UserRegisterDto
    {
        public int IdDocumentType { get; set; }
        public required string DocumentNumber { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public int Profile { get; set; }
        public string? SecretKey { get; set; } = "";
    }
}

