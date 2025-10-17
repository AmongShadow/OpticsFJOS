using Cun.Optica.Core.Domain.Entities.Catalogs;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cun.Optica.Core.Domain.Entities
{
    public class DocumentTypes : IBaseCatalogEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdDocumentType { get; set; }

        [MaxLength(50)]
        public string? Name { get; set; }
        public bool Status { get; set; }

        int IBaseCatalogEntity.Id
        {
            get => IdDocumentType;
            set => IdDocumentType = value;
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
