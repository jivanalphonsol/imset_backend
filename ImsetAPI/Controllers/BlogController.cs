using Imset.Filters;
using Imset.Models;
using BusinessAccessLayer;
using DataAccessLayer.Log;
using DataObject;
using Microsoft.AspNetCore.Mvc;

namespace Imset.Controllers
{
    /// <summary>Replaces Blog.aspx (list), DBlog.aspx (detail + sidebar) and Addblog.aspx (admin).</summary>
    [Route("api/Blog")]
    public class BlogController : BaseApiController
    {
        BlogBAL blogbal = new BlogBAL();

        // ------------------------------------------------------------ public reads

        [HttpGet("GetBlogList")]
        public IActionResult GetBlogList() => Read(nameof(GetBlogList), () => blogbal.GetBlogList(), r => (r.Success, r.Message, r.StatusCode));

        [HttpGet("GetBlogSidebar")]
        public IActionResult GetBlogSidebar() => Read(nameof(GetBlogSidebar), () => blogbal.GetBlogSidebar(), r => (r.Success, r.Message, r.StatusCode));

        [HttpGet("GetBlogDetail")]
        public IActionResult GetBlogDetail([FromQuery] int blogId) => Read(nameof(GetBlogDetail), () => blogbal.GetBlogDetail(blogId), r => (r.Success, r.Message, r.StatusCode));

        // ------------------------------------------------------------ admin

        [HttpGet("GetSubBlogList")]
        [ValidateToken]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult GetSubBlogList() => Read(nameof(GetSubBlogList), () => blogbal.GetSubBlogList(), r => (r.Success, r.Message, r.StatusCode));

        [HttpPost("AddBlog")]
        [ValidateToken]
        [Consumes("multipart/form-data")]
        public Task<IActionResult> AddBlog([FromForm] BlogFormModel form) =>
            WriteAsync(nameof(AddBlog), () => blogbal.AddBlog(ToRequest(form)));

        [HttpPost("UpdateBlog")]
        [ValidateToken]
        [Consumes("multipart/form-data")]
        public Task<IActionResult> UpdateBlog([FromForm] BlogFormModel form) =>
            WriteAsync(nameof(UpdateBlog), () => blogbal.UpdateBlog(ToRequest(form)));

        [HttpPost("DeleteBlog")]
        [ValidateToken]
        public Task<IActionResult> DeleteBlog([FromBody] BlogIdRequestDO request) =>
            WriteAsync(nameof(DeleteBlog), () => Task.FromResult(blogbal.DeleteBlog(request?.BlogId ?? 0)));

        /// <summary>Adds one tag row to a blog (tag id 9 = image, which requires the Image file).</summary>
        [HttpPost("AddBlogTag")]
        [ValidateToken]
        [Consumes("multipart/form-data")]
        public Task<IActionResult> AddBlogTag([FromForm] SubBlogFormModel form) =>
            WriteAsync(nameof(AddBlogTag), () => blogbal.AddBlogTag(ToRequest(form)));

        [HttpPost("UpdateSubBlog")]
        [ValidateToken]
        [Consumes("multipart/form-data")]
        public Task<IActionResult> UpdateSubBlog([FromForm] SubBlogFormModel form) =>
            WriteAsync(nameof(UpdateSubBlog), () => blogbal.UpdateSubBlog(ToRequest(form)));

        [HttpPost("DeleteSubBlog")]
        [ValidateToken]
        public Task<IActionResult> DeleteSubBlog([FromBody] SubBlogIdRequestDO request) =>
            WriteAsync(nameof(DeleteSubBlog), () => Task.FromResult(blogbal.DeleteSubBlog(request?.MainBlogId ?? 0)));

        // ------------------------------------------------------------ helpers

        private static BlogRequestDO ToRequest(BlogFormModel f) =>
            new BlogRequestDO { BlogId = f.BlogId, Title = f.Title, Description = f.Description, Image = ToUpload(f.Image) };

        private static SubBlogRequestDO ToRequest(SubBlogFormModel f) =>
            new SubBlogRequestDO { MainBlogId = f.MainBlogId, BlogId = f.BlogId, TagId = f.TagId, Description = f.Description, Image = ToUpload(f.Image) };

        private IActionResult Read<T>(string method, Func<T> call, Func<T, (bool Success, string Message, int StatusCode)> status)
        {
            try
            {
                var result = call();
                var (success, message, code) = status(result);
                if (!success) return HandleFailureResponse<string>(message, code);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Error(method, ex);
            }
        }

        private async Task<IActionResult> WriteAsync(string method, Func<Task<CommonResponseDO>> call)
        {
            try
            {
                var result = await call();
                if (!result.Success) return HandleFailureResponse<string>(result.Message, result.StatusCode);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Error(method, ex);
            }
        }

        private IActionResult Error(string method, Exception ex)
        {
            string message = "An error occurred while processing the blog request.";
            LoggerDAL.FnStoreErrorLog("BlogController", method, message, ex.StackTrace, ex.Message, CurrentUserName);
            return StatusCode(500, ApiResponse<object>.FailureResponse(message));
        }
    }
}
