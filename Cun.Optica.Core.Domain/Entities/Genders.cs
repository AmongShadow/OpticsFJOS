using Cun.Optica.Core.Domain.Entities.Catalogs;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Linq;

namespace Cun.Optica.Core.Domain.Entities
{
    public class Genders : IBaseCatalogEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdGender { get; set; }

        [MaxLength(10)]
        public string? Name { get; set; }
        public bool Status { get; set; }

        int IBaseCatalogEntity.Id
        {
            get => IdGender;
            set => IdGender = value;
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
