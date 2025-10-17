using Cun.Optica.Core.Application.Const;
using Cun.Optica.Core.Application.DTOs;
using Cun.Optica.Core.Application.Services.Invoice;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cun.Optica.Presentation.Api.Controllers
{
    [Authorize]
    [Route("api/medical")]
    [ApiController]
    public class PrescriptionsController(IPrescriptionsService prescriptionsService) : ControllerBase
    {
        #region Globals
        private readonly IPrescriptionsService _prescriptionsService = prescriptionsService;
        #endregion

        #region Services
        [HttpPost("insertprescription")]
        public async Task<IActionResult> PostInsertPrescriptionAsync(PrescriptionRegisterDto prescriptionRegisterDto)
        {
            try
            {
                var response = await _prescriptionsService.InsertPrescriptionAsync(prescriptionRegisterDto);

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

        [HttpGet("getallprescriptionsbypatient/{idPatient}")]
        public async Task<IActionResult> GetAllPrescriptionsByPatient([FromRoute] int idPatient)
        {
            try
            {
                var response = await _prescriptionsService.GetAllPrescriptionsByPatient(idPatient);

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

        [HttpGet("getallprescriptions")]
        public async Task<IActionResult> GetAllPrescriptions()
        {
            try
            {
                var response = await _prescriptionsService.GetAllPrescriptions();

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
