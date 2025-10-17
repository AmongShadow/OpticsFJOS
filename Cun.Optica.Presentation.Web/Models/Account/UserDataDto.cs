namespace Cun.Optica.Presentation.Web.Models.Account
{
    public class UserDataDto
    {
        public Guid IdUser { get; set; }
        public int IdDocumentType { get; set; }
        public string? DocumentType { get; set; }
        public string? DocumentNumber { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Token { get; set; }
        public int Profile { get; set; }
        public string? ProfileName { get; set; }
        public bool Status { get; set; }
        public string? Password { get; set; }
        public string? SecretKey { get; set; }

    }
}
