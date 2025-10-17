namespace Cun.Optica.Presentation.Web.Models.Invoice
{
    public class InvoiceRegisterDto
    {
        public int IdPatient { get; set; }
        public int? IdPrescription { get; set; }
        public int? IdLensType { get; set; }
        public int? IdGlassesType { get; set; }
        public int IdPaymentMethod { get; set; }
        public decimal? ConsultationFee { get; set; }
        public decimal TotalAmount { get; set; }
        public string? PaymentProofImage { get; set; }
        public string? ImageType { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
