using BusinessAccessLayer;
using DataAccessLayer.Log;
using DataObject;
using Imset.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Imset.Controllers
{
    /// <summary>Replaces Login.aspx / Logout.aspx.</summary>
    [Route("api/Auth")]
    public class LoginController : BaseApiController
    {
        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginDO loginDO)
        {
            try
            {
                var loginResponse = new LoginBAL().UserDetails(loginDO);
                if (!loginResponse.Success)
                {
                    LoggerDAL.FnStoreErrorLog("LoginController", "Login", loginResponse.Message, "", "");
                    return HandleFailureResponse<string>(loginResponse.Message, loginResponse.StatusCode);
                }
                return Ok(loginResponse);
            }
            catch (Exception ex)
            {
                string message = "Login failed !";
                LoggerDAL.FnStoreErrorLog("LoginController", "Login", message, ex.StackTrace, ex.Message);
                return StatusCode(500, ApiResponse<object>.FailureResponse(message));
            }
        }

        /// <summary>JWTs are stateless: the client discards the token. Kept for parity with Logout.aspx.</summary>
        [HttpPost("Logout")]
        [ValidateToken]
        public IActionResult Logout()
        {
            return Ok(ApiResponse<object>.SuccessResponse(null, "Logged out. Discard the token on the client."));
        }

        [HttpGet("GetCurrentUser")]
        [ValidateToken]
        public IActionResult GetCurrentUser()
        {
            return Ok(ApiResponse<object>.SuccessResponse(new { UserName = CurrentUserName }, "OK"));
        }
    }
}
