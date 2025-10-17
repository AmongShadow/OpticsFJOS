namespace Cun.Optica.Presentation.Web.Models
{
    public class ApiSettings
    {
        public string? BaseUrl { get; set; }
        public string? LoginUrl { get; set; }
        public Dictionary<string, CatalogEndpointConfig> Catalogs { get; set; } = [];
        public string? AllPatients { get; set; }
        public string? CreatePatient { get; set; }
        public string? PatientById { get; set; }
        public string? UpdatePatient { get; set; }
        public string? UpdateStatusPatient { get; set; }
        public string? PrescriptionsByPatient { get; set; }
        public string? AllPrescriptions { get; set; }
        public string? CreatePrescription { get; set; }
        public string? LensType { get; set; }
        public string? GlassesType { get; set; }
        public string? CreateInvoice { get; set; }
        public string? InvoiceByPatient { get; set; }
        public string? AllInvoices { get; set; }
        public string? CreateUser { get; set; }
        public string? UpdateUser { get; set; }
        public string? UpdatePassword { get; set; }
        public string? UpdateStatusUser { get; set; }
        public string? UpdateProfile { get; set; }
        public string? UserByDocument { get; set; }
        public string? AllUsers { get; set; }
        public string? CreateGlasses { get; set; }
        public string? UpdateGlasses { get; set; }
        public string? GlassesById { get; set; }
        public string? CreateLens { get; set; }
        public string? UpdateLens { get; set; }
        public string? LensById { get; set; }
    }

    public class CatalogEndpointConfig
    {
        public string? GetAll { get; set; }
        public string? Insert { get; set; }
        public string? Update { get; set; }
    }
}
