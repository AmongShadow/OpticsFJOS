using Cun.Optica.Core.Domain.Entities.Catalogs;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Linq;

namespace Cun.Optica.Core.Domain.Entities
{
    public class Profiles : IBaseCatalogEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdProfile { get; set; }

        [MaxLength(100)]
        public string? ProfileName { get; set; }
        public bool Status { get; set; }

        int IBaseCatalogEntity.Id
        {
            get => IdProfile;
            set => IdProfile = value;
        }

        string IBaseCatalogEntity.Name
        {
            get => ProfileName!;
            set => ProfileName = value;
        }

        bool IBaseCatalogEntity.Status
        {
            get => Status;
            set => Status = value;
        }
    }
}
