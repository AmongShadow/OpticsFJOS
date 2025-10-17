using Cun.Optica.Core.Domain.Entities.Catalogs;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Linq;

namespace Cun.Optica.Core.Domain.Entities
{
    public class Relationships : IBaseCatalogEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdRelationship { get; set; }

        [MaxLength(50)]
        public string? Name { get; set; }
        public bool Status { get; set; }

        int IBaseCatalogEntity.Id
        {
            get => IdRelationship;
            set => IdRelationship = value;
        }

        string IBaseCatalogEntity.Name
        {
            get => Name!;
            set => Name = value;
        }

        bool IBaseCatalogEntity.Status
        {
            get => Status;
            set => Status = value;
        }
    }
}
