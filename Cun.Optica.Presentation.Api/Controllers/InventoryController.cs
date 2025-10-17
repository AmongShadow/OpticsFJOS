using Cun.Optica.Core.Application.Const;
using Cun.Optica.Core.Application.DTOs;
using Cun.Optica.Core.Application.Services.Inventory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cun.Optica.Presentation.Api.Controllers
{
    [Authorize]
    [Route("api/inventory")]
    [ApiController]
    public class InventoryController(IInventoryService inventoryService) : ControllerBase
    {
        #region Globals
        private readonly IInventoryService _inventoryService = inventoryService;
        #endregion

        #region Services
        [HttpPost("insertglasstype")]
        public async Task<IActionResult> PostInsertGlassTypeAsync(GlassesTypeDto glassesTypeDto)
        {
            try
            {
                var response = await _inventoryService.InsertGlassesTypeAsync(glassesTypeDto);

                if (response.Status)
                    return new OkObjectResult(response);
                else
                    return new BadRequestObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new ApiResponse<string>(ApplicationConst.Bad, ex.Message));
            }
        }

        [HttpPost("updateglasstype")]
        public async Task<IActionResult> PostUpdateGlassTypeAsync(GlassesTypeDto glassesTypeDto)
        {
            try
            {
                var response = await _inventoryService.UpdateGlassesTypeAsync(glassesTypeDto);

                if (response.Status)
                    return new OkObjectResult(response);
                else
                    return new BadRequestObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new ApiResponse<string>(ApplicationConst.Bad, ex.Message));
            }
        }

        [HttpGet("getglassestypebyid/{idGlasses}")]
        public async Task<IActionResult> GetGlassesTypeByIdAsync([FromRoute]int idGlasses)
        {
            try
            {
                var response = await _inventoryService.GetGlassesTypeByIdAsync(idGlasses);

                if (response.Status)
                    return new OkObjectResult(response);
                else
                    return new BadRequestObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new ApiResponse<string>(ApplicationConst.Bad, ex.Message));
            }
        }

        [HttpGet("getglassestypes")]
        public async Task<IActionResult> GetGlassesTypesAsync()
        {
            try
            {
                var response = await _inventoryService.GetGlassesTypesAsync();

                if (response.Status)
                    return new OkObjectResult(response);
                else
                    return new BadRequestObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new ApiResponse<string>(ApplicationConst.Bad, ex.Message));
            }
        }

        [HttpPost("insertlenstype")]
        public async Task<IActionResult> PostInsertLensTypeAsync(LensTypeDto lensTypeDto)
        {
            try
            {
                var response = await _inventoryService.InsertLensTypeAsync(lensTypeDto);

                if (response.Status)
                    return new OkObjectResult(response);
                else
                    return new BadRequestObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new ApiResponse<string>(ApplicationConst.Bad, ex.Message));
            }
        }

        [HttpPost("updatelenstype")]
        public async Task<IActionResult> PostUpdateLensTypeeAsync(LensTypeDto lensTypeDto)
        {
            try
            {
                var response = await _inventoryService.UpdateLensTypeAsync(lensTypeDto);

                if (response.Status)
                    return new OkObjectResult(response);
                else
                    return new BadRequestObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new ApiResponse<string>(ApplicationConst.Bad, ex.Message));
            }
        }

        [HttpGet("getlenstypebyid/{idLens}")]
        public async Task<IActionResult> GetLensTypeByIdAsync([FromRoute]int idLens)
        {
            try
            {
                var response = await _inventoryService.GetLensTypeByIdAsync(idLens);

                if (response.Status)
                    return new OkObjectResult(response);
                else
                    return new BadRequestObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new ApiResponse<string>(ApplicationConst.Bad, ex.Message));
            }
        }

        [HttpGet("getlenstypes")]
        public async Task<IActionResult> GetLensTypesAsync()
        {
            try
            {
                var response = await _inventoryService.GetLensTypesAsync();

                if (response.Status)
                    return new OkObjectResult(response);
                else
                    return new BadRequestObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new ApiResponse<string>(ApplicationConst.Bad, ex.Message));
            }
        }
        #endregion
    }
}
