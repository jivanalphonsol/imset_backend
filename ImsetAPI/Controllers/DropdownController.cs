using BusinessAccessLayer;
using DataAccessLayer.Log;
using DataObject;
using Imset.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Imset.Controllers
{
    /// <summary>Dropdown data (was ddlproducttypebind / ddlBuyProducttype / ddlQuantityBind, duplicated in Home, Services and Site1).</summary>
    [Route("api/Dropdown")]
    public class DropdownController : BaseApiController
    {
        DropdownBAL dropdownbal = new DropdownBAL();

        [HttpGet("GetEquipmentTypes")]
        public IActionResult GetEquipmentTypes() => Run(nameof(GetEquipmentTypes), () => dropdownbal.GetEquipmentTypes());

        [HttpGet("GetBuyTypes")]
        public IActionResult GetBuyTypes() => Run(nameof(GetBuyTypes), () => dropdownbal.GetBuyTypes());

        [HttpGet("GetQuantities")]
        public IActionResult GetQuantities() => Run(nameof(GetQuantities), () => dropdownbal.GetQuantities());

        [HttpGet("GetBlogTags")]
        [ValidateToken]
        public IActionResult GetBlogTags() => Run(nameof(GetBlogTags), () => dropdownbal.GetBlogTags());

        private IActionResult Run(string method, Func<DropdownResponseDO> call)
        {
            try
            {
                var result = call();
                if (!result.Success)
                    return HandleFailureResponse<string>(result.Message, result.StatusCode);
                return Ok(result);
            }
            catch (Exception ex)
            {
                string message = "An error occurred while fetching dropdown data.";
                LoggerDAL.FnStoreErrorLog("DropdownController", method, message, ex.StackTrace, ex.Message, CurrentUserName);
                return StatusCode(500, ApiResponse<object>.FailureResponse(message));
            }
        }
    }
}
