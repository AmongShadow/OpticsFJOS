using Cun.Optica.Core.Domain.Entities.Catalogs;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Linq;

namespace Cun.Optica.Core.Domain.Entities
{
    public class PaymentMethods : IBaseCatalogEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdPaymentMethod { get; set; }

        [MaxLength(100)]
        public string? Name { get; set; }
        public bool Status { get; set; }

        int IBaseCatalogEntity.Id
        {
            get => IdPaymentMethod;
            set => IdPaymentMethod = value;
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
