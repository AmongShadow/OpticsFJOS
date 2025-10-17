using Cun.Optica.Core.Application.Const;
using Cun.Optica.Core.Application.DTOs;
using Cun.Optica.Core.Application.Services.Invoice;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cun.Optica.Presentation.Api.Controllers
{
    [Authorize]
    [Route("api/invoice")]
    [ApiController]
    public class InvoiceController(IInvoiceService invoiceService) : ControllerBase
    {
        #region Globals
        private readonly IInvoiceService _invoiceService = invoiceService;
        #endregion

        #region Services
        [HttpPost("insertinvoice")]
        public async Task<IActionResult> PostInsertInvoiceAsync(InvoiceRegisterDto invoiceRegisterDto)
        {
            try
            {
                var response = await _invoiceService.InsertInvoiceAsync(invoiceRegisterDto);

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

        [HttpGet("getallinvoicebypatient/{idPatient}")]
        public async Task<IActionResult> GetAllInvoiceByPatientAsync([FromRoute] int idPatient)
        {
            try
            {
                var response = await _invoiceService.GetAllInvoiceByPatientAsync(idPatient);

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

        [HttpGet("getallinvoices")]
        public async Task<IActionResult> GetAllInvoicesAsync()
        {
            try
            {
                var response = await _invoiceService.GetAllInvoicesAsync();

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
