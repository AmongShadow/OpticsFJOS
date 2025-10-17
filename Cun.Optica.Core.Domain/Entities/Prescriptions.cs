using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cun.Optica.Core.Domain.Entities
{
    public class Prescriptions
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdPrescription { get; set; }
        public int IdPatient { get; set; }
        public decimal? RightEyeSphereFar { get; set; }
        public decimal? LeftEyeSphereFar { get; set; }
        public decimal? RightEyeCylinderFar { get; set; }
        public decimal? LeftEyeCylinderFar { get; set; }
        public int? RightEyeAxisFar { get; set; }
        public int? LeftEyeAxisFar { get; set; }

        [MaxLength(10)]
        public string? RightEyeVisualAcuityFar { get; set; }

        [MaxLength(10)]
        public string? LeftEyeVisualAcuityFar { get; set; }
        public decimal? RightEyeSphereNear { get; set; }
        public decimal? LeftEyeSphereNear { get; set; }
        public decimal? RightEyeCylinderNear { get; set; }
        public decimal? LeftEyeCylinderNear { get; set; }
        public int? RightEyeAxisNear { get; set; }
        public int? LeftEyeAxisNear { get; set; }

        [MaxLength(10)]
        public string? RightEyeVisualAcuityNear { get; set; }

        [MaxLength(10)]
        public string? LeftEyeVisualAcuityNear { get; set; }

        [MaxLength(255)]
        public string? Diagnosis { get; set; }
        public string? Observations { get; set; }
        public int IdLensType { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreateDate { get; set; }
        public virtual Patients? Patients { get; set; }
        public virtual LensTypes? LensTypes { get; set; }
        public virtual Users? Users { get; set; }
    }
}
