using System.ComponentModel.DataAnnotations.Schema;

namespace Cun.Optica.Presentation.Web.Models.Prescription
{
    public class PrescriptionDataDto
    {
        public int IdPrescription { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? DocumentType { get; set; }
        public string? DocumentNumber { get; set; }
        public DateTime? BirthDate { get; set; }
        public int? Age { get; set; }
        public string? Gender { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? ResponsibleName { get; set; }
        public string? ResponsiblePhone { get; set; }
        public decimal? RightEyeSphereFar { get; set; }
        public decimal? LeftEyeSphereFar { get; set; }
        public decimal? RightEyeCylinderFar { get; set; }
        public decimal? LeftEyeCylinderFar { get; set; }
        public int? RightEyeAxisFar { get; set; }
        public int? LeftEyeAxisFar { get; set; }
        public string? RightEyeVisualAcuityFar { get; set; }
        public string? LeftEyeVisualAcuityFar { get; set; }
        public decimal? RightEyeSphereNear { get; set; }
        public decimal? LeftEyeSphereNear { get; set; }
        public decimal? RightEyeCylinderNear { get; set; }
        public decimal? LeftEyeCylinderNear { get; set; }
        public int? RightEyeAxisNear { get; set; }
        public int? LeftEyeAxisNear { get; set; }
        public string? RightEyeVisualAcuityNear { get; set; }
        public string? LeftEyeVisualAcuityNear { get; set; }
        public string? Diagnosis { get; set; }
        public string? Observations { get; set; }
        public int IdLensType { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreateDate { get; set; }

        [NotMapped]
        public string ResumenPrescripcion => $"Fecha: {CreateDate?.ToString("dd/MM/yyyy")} - Diagnóstico: {(Diagnosis ?? "N/A")}";
    }
}
