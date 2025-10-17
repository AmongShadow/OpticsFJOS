using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cun.Optica.Core.Domain.Entities
{
    public class Invoices
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdInvoice { get; set; }
        public int IdPatient { get; set; }
        public int? IdPrescription { get; set; }
        public int? IdLensType { get; set; }
        public int? IdGlassesType { get; set; }
        public int IdPaymentMethod { get; set; }
        public decimal? ConsultationFee { get; set; }
        public decimal TotalAmount { get; set; }
        public byte[]? PaymentProofImage { get; set; }

        [MaxLength(10)]
        public string? ImageType { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? ModifyDate { get; set; }

        public virtual Patients? Patients { get; set; }
        public virtual Prescriptions? Prescriptions { get; set; }
        public virtual LensTypes? LensTypes { get; set; }
        public virtual GlassesTypes? GlassesTypes { get; set; }
        public virtual PaymentMethods? PaymentMethods { get; set; }
    }
}
