using Cun.Optica.Presentation.Web.Models;
using Cun.Optica.Presentation.Web.Models.Inventory;

namespace Cun.Optica.Presentation.Web.Services.Interfaces
{
    public interface IInventoryService
    {
        Task<ApiResponse<List<LensTypeDto>>> GetLensType();
        Task<ApiResponse<string>> InsertLensType(LensTypeDto lensTypeDto);
        Task<ApiResponse<string>> UpdateLensType(LensTypeDto lensTypeDto);
        Task<ApiResponse<LensTypeDto>> GetLensTypeById(int idLensType);
        Task<ApiResponse<List<GlassesTypeDto>>> GetGlassesType();
        Task<ApiResponse<string>> InsertGlassesType(GlassesTypeDto glassesTypeDto);
        Task<ApiResponse<string>> UpdateGlassesType(GlassesTypeDto glassesTypeDto);
        Task<ApiResponse<GlassesTypeDto>> GetGlassesTypeById(int idLensType);
    }
}
