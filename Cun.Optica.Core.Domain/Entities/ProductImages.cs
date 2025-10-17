using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cun.Optica.Core.Domain.Entities
{
    public class ProductImages
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdImage { get; set; }
        public int? IdLensType { get; set; }
        public int? IdGlassesType { get; set; }
        public required byte[] Image { get; set; }

        [MaxLength(10)]
        public required string ImageType { get; set; }
        public DateTime CreateDate { get; set; }

        public virtual LensTypes? LensTypes { get; set; }
        public virtual GlassesTypes? GlassesTypes { get; set; }
    }
}
