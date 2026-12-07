using DataObject;
using Microsoft.AspNetCore.Mvc;

namespace Imset.Controllers
{
    public class BaseApiController : ControllerBase
    {
        protected IActionResult HandleFailureResponse<T>(string message, int statusCode)
        {
            var response = new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = statusCode,
            };

            return statusCode switch
            {
                400 => BadRequest(response),
                401 => Unauthorized(response),
                403 => StatusCode(403, response),
                404 => NotFound(response),
                409 => Conflict(response),
                _ => StatusCode(statusCode, response)
            };
        }

        /// <summary>Admin user name set by [ValidateToken] (empty for public endpoints).</summary>
        protected string CurrentUserName => HttpContext.Items["UserName"]?.ToString() ?? "";

        protected static UploadedFileDO ToUpload(IFormFile file) =>
            file == null || file.Length == 0
                ? null
                : new UploadedFileDO { FileName = file.FileName, Length = file.Length, Content = file.OpenReadStream() };
    }
}
