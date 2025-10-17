namespace Cun.Optica.Core.Domain.Entities.Catalogs
{
    public interface IBaseCatalogEntity
    {
        int Id { get; set; }
        string Name { get; set; }
        bool Status { get; set; }
    }
}
