namespace Cun.Optica.Presentation.Web.Models.Account
{
    public class UserRegisterDto
    {
        public int IdDocumentType { get; set; }
        public string? DocumentNumber { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public int Profile { get; set; }
        public string? SecretKey { get; set; }
    }
}
