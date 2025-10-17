using Cun.Optica.Presentation.Web.Models;
using Cun.Optica.Presentation.Web.Models.Catalog;

namespace Cun.Optica.Presentation.Web.Services.Interfaces
{
    public interface ICatalogService
    {
        Task<ApiResponse<List<CatalogDto>>> GetCatalogAsync(string relativeUrl);
        Task<ApiResponse<string>> InsertCatalogAsync(string relativeUrl, CatalogDto catalogDto);
        Task<ApiResponse<string>> UpdateCatalogAsync(string relativeUrl, CatalogDto catalogDto);
    }
}
