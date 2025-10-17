using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cun.Optica.Core.Domain.Entities
{
    public class GlassesTypes
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdGlassesType { get; set; }

        [MaxLength(100)]
        public required string Name { get; set; }

        [MaxLength(255)]
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public bool Status { get; set; }
        public virtual ProductImages? ProductImages { get; set; }
    }
}
