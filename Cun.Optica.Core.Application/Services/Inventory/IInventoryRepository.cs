using Cun.Optica.Core.Application.DTOs;

namespace Cun.Optica.Core.Application.Services.Inventory
{
    public interface IInventoryRepository
    {
        Task<ApiResponse<string>> InsertGlassesTypeAsync(GlassesTypeDto glassesTypeDto);
        Task<ApiResponse<string>> UpdateGlassesTypeAsync(GlassesTypeDto glassesTypeDto);
        Task<ApiResponse<GlassesTypeDto>> GetGlassesTypeByIdAsync(int IdGlasses);
        Task<ApiResponse<List<GlassesTypeDto>>> GetGlassesTypesAsync();
        Task<ApiResponse<string>> InsertLensTypeAsync(LensTypeDto lensTypeDto);
        Task<ApiResponse<string>> UpdateLensTypeAsync(LensTypeDto lensTypeDto);
        Task<ApiResponse<LensTypeDto>> GetLensTypeByIdAsync(int IdLens);
        Task<ApiResponse<List<LensTypeDto>>> GetLensTypesAsync();
    }
}
