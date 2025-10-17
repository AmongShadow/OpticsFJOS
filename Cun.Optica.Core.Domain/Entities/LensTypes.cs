using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Cun.Optica.Core.Domain.Entities
{
    public class LensTypes
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdLensType { get; set; }

        [MaxLength(100)]
        public required string Name { get; set; }

        [MaxLength(255)]
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public bool Status { get; set; }
        public virtual ProductImages? ProductImages { get; set; }
    }
}
