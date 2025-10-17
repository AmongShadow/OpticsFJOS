using Cun.Optica.Core.Application.Const;
using Cun.Optica.Core.Application.DTOs;
using Cun.Optica.Core.Application.Services.Pacient;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cun.Optica.Presentation.Api.Controllers
{
    [Authorize]
    [Route("api/pacient")]
    [ApiController]
    public class PatientsController(IPatientsService patientsService) : ControllerBase
    {
        #region Globals
        private readonly IPatientsService _patientsService = patientsService;
        #endregion

        #region Services
        [HttpPost("registerpatient")]
        public async Task<IActionResult> PostInsertPatientAsync(PatientRegisterDto patientDataDto)
        {
            try
            {
                var response = await _patientsService.InsertPatientAsync(patientDataDto);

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

        [HttpPost("updatepatientdata")]
        public async Task<IActionResult> PostUpdatePatientDataAsync(PatientDataDto patientDataDto)
        {
            try
            {
                var response = await _patientsService.UpdatePatientDataAsync(patientDataDto);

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

        [HttpPost("updatestatuspatient")]
        public async Task<IActionResult> PostUpdateStatusPatientAsync(PatientStatusDto patientStatusDto)
        {
            try
            {
                var response = await _patientsService.UpdateStatusPatientAsync(patientStatusDto);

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

        [HttpGet("getpatientbydocument/{numberDocument}")]
        public async Task<IActionResult> GetPatientByDocumentAsync([FromRoute] string numberDocument)
        {
            try
            {
                var response = await _patientsService.GetPatientByDocumentAsync(numberDocument);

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

        [HttpGet("getpatientbyid/{idPatient}")]
        public async Task<IActionResult> GetPatientByIdAsync([FromRoute] int idPatient)
        {
            try
            {
                var response = await _patientsService.GetPatientByIdAsync(idPatient);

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

        [HttpGet("getallpatients")]
        public async Task<IActionResult> GetAllPatientsAsync()
        {
            try
            {
                var response = await _patientsService.GetAllPatientsAsync();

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
