using Cun.Optica.Core.Application.Const;
using Cun.Optica.Core.Application.DTOs;
using Cun.Optica.Core.Application.Services.Catalogs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cun.Optica.Presentation.Api.Controllers
{
    [Authorize]
    [Route("api/catalogs")]
    [ApiController]
    public class CatalogsController(ICatalogsService catalogsService) : ControllerBase
    {
        #region Globals
        private readonly ICatalogsService _catalogsService = catalogsService;
        #endregion

        #region Services
        #region Profiles
        [HttpPost("profile/insert")]
        public async Task<IActionResult> PostInsertProfileAsync(CatalogDto catalogDto)
        {
            try
            {
                var response = await _catalogsService.InsertProfileAsync(catalogDto);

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

        [HttpPost("profile/update")]
        public async Task<IActionResult> PostUpdateProfileAsync(CatalogDto catalogDto)
        {
            try
            {
                var response = await _catalogsService.UpdateProfileAsync(catalogDto);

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

        [HttpGet("profile/getall")]
        public async Task<IActionResult> GetProfilesAsync()
        {
            try
            {
                var response = await _catalogsService.GetProfiles();

                if (response.Status)
                    return new OkObjectResult(response);
                else
                    return new NotFoundObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new ApiResponse<string>(ApplicationConst.Bad, ex.Message));
            }
        }
        #endregion

        #region DocumentTypes
        [HttpPost("documenttype/insert")]
        public async Task<IActionResult> PostInsertDocumentTypeAsync(CatalogDto catalogDto)
        {
            try
            {
                var response = await _catalogsService.InsertDocumentTypeAsync(catalogDto);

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

        [HttpPost("documenttype/update")]
        public async Task<IActionResult> PostUpdateDocumentTypeAsync(CatalogDto catalogDto)
        {
            try
            {
                var response = await _catalogsService.UpdateDocumentTypeAsync(catalogDto);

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

        [HttpGet("documenttype/getall")]
        public async Task<IActionResult> GetDocumentTypesAsync()
        {
            try
            {
                var response = await _catalogsService.GetDocumentTypes();

                if (response.Status)
                    return new OkObjectResult(response);
                else
                    return new NotFoundObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new ApiResponse<string>(ApplicationConst.Bad, ex.Message));
            }
        }
        #endregion

        #region MaritalStatuses
        [HttpPost("maritalstatus/insert")]
        public async Task<IActionResult> PostInsertMaritalStatusAsync(CatalogDto catalogDto)
        {
            try
            {
                var response = await _catalogsService.InsertMaritalStatusAsync(catalogDto);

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

        [HttpPost("maritalstatus/update")]
        public async Task<IActionResult> PostUpdateMaritalStatusAsync(CatalogDto catalogDto)
        {
            try
            {
                var response = await _catalogsService.UpdateMaritalStatusAsync(catalogDto);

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

        [HttpGet("maritalstatus/getall")]
        public async Task<IActionResult> GetMaritalStatusesAsync()
        {
            try
            {
                var response = await _catalogsService.GetMaritalStatuses();

                if (response.Status)
                    return new OkObjectResult(response);
                else
                    return new NotFoundObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new ApiResponse<string>(ApplicationConst.Bad, ex.Message));
            }
        }
        #endregion

        #region Genders
        [HttpPost("gender/insert")]
        public async Task<IActionResult> PostInsertGenderAsync(CatalogDto catalogDto)
        {
            try
            {
                var response = await _catalogsService.InsertGenderAsync(catalogDto);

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

        [HttpPost("gender/update")]
        public async Task<IActionResult> PostUpdateGenderAsync(CatalogDto catalogDto)
        {
            try
            {
                var response = await _catalogsService.UpdateGenderAsync(catalogDto);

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

        [HttpGet("gender/getall")]
        public async Task<IActionResult> GetGendersAsync()
        {
            try
            {
                var response = await _catalogsService.GetGenders();

                if (response.Status)
                    return new OkObjectResult(response);
                else
                    return new NotFoundObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new ApiResponse<string>(ApplicationConst.Bad, ex.Message));
            }
        }
        #endregion

        #region LinkageTypes
        [HttpPost("linkagetype/insert")]
        public async Task<IActionResult> PostInsertLinkageTypeAsync(CatalogDto catalogDto)
        {
            try
            {
                var response = await _catalogsService.InsertLinkageTypeAsync(catalogDto);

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

        [HttpPost("linkagetype/update")]
        public async Task<IActionResult> PostUpdateLinkageTypeAsync(CatalogDto catalogDto)
        {
            try
            {
                var response = await _catalogsService.UpdateLinkageTypeAsync(catalogDto);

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

        [HttpGet("linkagetype/getall")]
        public async Task<IActionResult> GetLinkageTypesAsync()
        {
            try
            {
                var response = await _catalogsService.GetLinkageTypes();

                if (response.Status)
                    return new OkObjectResult(response);
                else
                    return new NotFoundObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new ApiResponse<string>(ApplicationConst.Bad, ex.Message));
            }
        }
        #endregion

        #region Relationships
        [HttpPost("relationship/insert")]
        public async Task<IActionResult> PostInsertRelationshipAsync(CatalogDto catalogDto)
        {
            try
            {
                var response = await _catalogsService.InsertRelationshipAsync(catalogDto);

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

        [HttpPost("relationship/update")]
        public async Task<IActionResult> PostUpdateRelationshipAsync(CatalogDto catalogDto)
        {
            try
            {
                var response = await _catalogsService.UpdateRelationshipAsync(catalogDto);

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

        [HttpGet("relationship/getall")]
        public async Task<IActionResult> GetRelationshipsAsync()
        {
            try
            {
                var response = await _catalogsService.GetRelationships();

                if (response.Status)
                    return new OkObjectResult(response);
                else
                    return new NotFoundObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new ApiResponse<string>(ApplicationConst.Bad, ex.Message));
            }
        }
        #endregion

        #region PaymentMethods
        [HttpPost("paymentMethod/insert")]
        public async Task<IActionResult> PostInsertPaymentMethodAsync(CatalogDto catalogDto)
        {
            try
            {
                var response = await _catalogsService.InsertPaymentMethodAsync(catalogDto);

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

        [HttpPost("paymentMethod/update")]
        public async Task<IActionResult> PostUpdatePaymentMethodAsync(CatalogDto catalogDto)
        {
            try
            {
                var response = await _catalogsService.UpdatePaymentMethodAsync(catalogDto);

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

        [HttpGet("paymentMethod/getall")]
        public async Task<IActionResult> GetPaymentMethodsAsync()
        {
            try
            {
                var response = await _catalogsService.GetPaymentMethods();

                if (response.Status)
                    return new OkObjectResult(response);
                else
                    return new NotFoundObjectResult(response);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult(new ApiResponse<string>(ApplicationConst.Bad, ex.Message));
            }
        }
        #endregion
        #endregion
    }
}
