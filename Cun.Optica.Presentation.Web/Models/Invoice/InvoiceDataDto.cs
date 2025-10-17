using Cun.Optica.Presentation.Web.Models.Catalog;
using Cun.Optica.Presentation.Web.Models.Inventory;
using Cun.Optica.Presentation.Web.Models.Patient;
using Cun.Optica.Presentation.Web.Models.Prescription;

namespace Cun.Optica.Presentation.Web.Models.Invoice
{
    public class InvoiceDataDto
    {
        public int IdInvoice { get; set; }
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
        public virtual PatientDataDto? Patients { get; set; }
        public virtual PrescriptionDataDto? Prescriptions { get; set; }
        public virtual LensTypeDto? LensTypes { get; set; }
        public virtual GlassesTypeDto? GlassesTypes { get; set; }
        public virtual CatalogDto? PaymentMethods { get; set; }
    }
}
