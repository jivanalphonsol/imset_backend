using BusinessAccessLayer;
using DataAccessLayer.Log;
using DataObject;
using Imset.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Imset.Controllers
{
    /// <summary>Replaces Contact.aspx, Index.aspx (enquiry), Home/Services/Site1 (quotation) and ViewLeadgeneration.aspx.</summary>
    [Route("api/Lead")]
    public class LeadController : BaseApiController
    {
        LeadBAL leadbal = new LeadBAL();

        // ------------------------------------------------------------ public submissions

        [HttpPost("SubmitContactLead")]
        public IActionResult SubmitContactLead([FromBody] ContactLeadDO request) =>
            RunWrite(nameof(SubmitContactLead), () => leadbal.SubmitContactLead(request));

        [HttpPost("SubmitQuickLead")]
        public IActionResult SubmitQuickLead([FromBody] QuickLeadDO request) =>
            RunWrite(nameof(SubmitQuickLead), () => leadbal.SubmitQuickLead(request));

        [HttpPost("SubmitQuotationLead")]
        public IActionResult SubmitQuotationLead([FromBody] QuotationLeadDO request) =>
            RunWrite(nameof(SubmitQuotationLead), () => leadbal.SubmitQuotationLead(request));

        // ------------------------------------------------------------ admin (was ViewLeadgeneration.aspx)

        [HttpGet("GetContactLeads")]
        //[ValidateToken]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult GetContactLeads()
        {
            try
            {
                var result = leadbal.GetContactLeads();
                if (!result.Success) return HandleFailureResponse<string>(result.Message, result.StatusCode);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Error(nameof(GetContactLeads), ex);
            }
        }

        [HttpGet("GetQuotationLeads")]
        [ValidateToken]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult GetQuotationLeads([FromQuery] LeadListRequestDO request)
        {
            try
            {
                var result = leadbal.GetQuotationLeads(request);
                if (!result.Success) return HandleFailureResponse<string>(result.Message, result.StatusCode);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Error(nameof(GetQuotationLeads), ex);
            }
        }

        [HttpGet("ExportContactLeads")]
        [ValidateToken]
        public IActionResult ExportContactLeads() => Export(nameof(ExportContactLeads), () => leadbal.ExportContactLeads());

        [HttpGet("ExportQuotationLeads")]
        [ValidateToken]
        public IActionResult ExportQuotationLeads() => Export(nameof(ExportQuotationLeads), () => leadbal.ExportQuotationLeads());

        // ------------------------------------------------------------ helpers

        private IActionResult RunWrite(string method, Func<LeadResponseDO> call)
        {
            try
            {
                var result = call();
                if (!result.Success)
                {
                    LoggerDAL.FnStoreErrorLog("LeadController", method, result.Message, "", "");
                    return HandleFailureResponse<string>(result.Message, result.StatusCode);
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Error(method, ex);
            }
        }

        private IActionResult Export(string method, Func<LeadExportResponseDO> call)
        {
            try
            {
                var result = call();
                if (!result.Success) return HandleFailureResponse<string>(result.Message, result.StatusCode);
                return File(result.FileBytes, "application/ms-excel", result.FileName);
            }
            catch (Exception ex)
            {
                return Error(method, ex);
            }
        }

        private IActionResult Error(string method, Exception ex)
        {
            string message = "An error occurred while processing the lead request.";
            LoggerDAL.FnStoreErrorLog("LeadController", method, message, ex.StackTrace, ex.Message, CurrentUserName);
            return StatusCode(500, ApiResponse<object>.FailureResponse(message));
        }
    }
}
