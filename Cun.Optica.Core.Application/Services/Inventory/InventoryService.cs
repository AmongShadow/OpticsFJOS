using Cun.Optica.Core.Application.DTOs;

namespace Cun.Optica.Core.Application.Services.Inventory
{
    public class InventoryService(IInventoryRepository inventoryRepository) : IInventoryService
    {
        #region Globals
        private readonly IInventoryRepository _inventoryRerpository = inventoryRepository;
        #endregion

        #region Methods Async
        public async Task<ApiResponse<string>> InsertGlassesTypeAsync(GlassesTypeDto glassesTypeDto)
            => await _inventoryRerpository.InsertGlassesTypeAsync(glassesTypeDto);

        public async Task<ApiResponse<string>> UpdateGlassesTypeAsync(GlassesTypeDto glassesTypeDto)
            => await _inventoryRerpository.UpdateGlassesTypeAsync(glassesTypeDto);

        public async Task<ApiResponse<GlassesTypeDto>> GetGlassesTypeByIdAsync(int IdGlasses)
            => await _inventoryRerpository.GetGlassesTypeByIdAsync(IdGlasses);

        public async Task<ApiResponse<List<GlassesTypeDto>>> GetGlassesTypesAsync()
            => await _inventoryRerpository.GetGlassesTypesAsync();

        public async Task<ApiResponse<string>> InsertLensTypeAsync(LensTypeDto lensTypeDto)
            => await _inventoryRerpository.InsertLensTypeAsync(lensTypeDto);

        public async Task<ApiResponse<string>> UpdateLensTypeAsync(LensTypeDto lensTypeDto)
            => await _inventoryRerpository.UpdateLensTypeAsync(lensTypeDto);

        public async Task<ApiResponse<LensTypeDto>> GetLensTypeByIdAsync(int IdLens)
            => await _inventoryRerpository.GetLensTypeByIdAsync(IdLens);

        public async Task<ApiResponse<List<LensTypeDto>>> GetLensTypesAsync()
            => await _inventoryRerpository.GetLensTypesAsync();
        #endregion
    }
}
