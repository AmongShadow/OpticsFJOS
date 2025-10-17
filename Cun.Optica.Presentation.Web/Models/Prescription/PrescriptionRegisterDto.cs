namespace Cun.Optica.Presentation.Web.Models.Prescription
{
    public class PrescriptionRegisterDto
    {
        public int IdPatient { get; set; }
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
        public Guid CreatedBy { get; set; }
    }
}
