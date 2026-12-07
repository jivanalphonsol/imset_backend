using BusinessAccessLayer;
using DataObject;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Imset.Filters
{
    /// <summary>
    /// Validates the JWT in the Authorization header (same approach as Health_360: no AddAuthentication middleware).
    /// On success the user name is available in HttpContext.Items["UserName"] (replaces Session["UserName"]).
    /// </summary>
    public class ValidateTokenAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var authHeader = context.HttpContext.Request.Headers["Authorization"].ToString();
            var tokenValidation = AuthTokenBAL.CheckValidToken(authHeader);

            if (string.IsNullOrWhiteSpace(authHeader) || tokenValidation[0] != "true")
            {
                context.Result = new UnauthorizedObjectResult(
                    ApiResponse<object>.FailureResponse("Unauthorized: " + (tokenValidation[1] ?? "Missing token")));
                return;
            }

            var userName = AuthTokenBAL.GetUserNameFromToken(authHeader);
            if (userName == null)
            {
                context.Result = new UnauthorizedObjectResult(
                    ApiResponse<object>.FailureResponse("Unauthorized: Invalid token"));
                return;
            }

            context.HttpContext.Items["UserName"] = userName;
            base.OnActionExecuting(context);
        }
    }
}
