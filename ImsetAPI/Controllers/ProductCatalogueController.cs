using BusinessAccessLayer;
using DataAccessLayer.Log;
using DataObject;
using Imset.Filters;
using Imset.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace Imset.Controllers
{
    /// <summary>Replaces AddProductCatalogue.aspx, ViewProductCatalogue.aspx and the catalogue list/download on Index.aspx.</summary>
    [Route("api/ProductCatalogue")]
    public class ProductCatalogueController : BaseApiController
    {
        ProductCatalogueBAL cataloguebal = new ProductCatalogueBAL();

        // ------------------------------------------------------------ public

        [HttpGet("GetCatalogueList")]
        public IActionResult GetCatalogueList()
        {
            try
            {
                var result = cataloguebal.GetCatalogueList();
                if (!result.Success) return HandleFailureResponse<string>(result.Message, result.StatusCode);
                return Ok(result);
            }
            catch (Exception ex) { return Error(nameof(GetCatalogueList), ex); }
        }

        [HttpGet("DownloadCatalogue")]
        public IActionResult DownloadCatalogue([FromQuery] string fileName)
        {
            try
            {
                var result = cataloguebal.GetDownloadPath(fileName);
                if (!result.Success) return HandleFailureResponse<string>(result.Message, result.StatusCode);
                return PhysicalFile(result.PhysicalPath, "application/pdf", Path.GetFileName(fileName));
            }
            catch (Exception ex) { return Error(nameof(DownloadCatalogue), ex); }
        }

        // ------------------------------------------------------------ admin

        [HttpGet("GetCatalogueById")]
        [ValidateToken]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult GetCatalogueById([FromQuery] int productCatalogId)
        {
            try
            {
                var result = cataloguebal.GetCatalogueById(productCatalogId);
                if (!result.Success) return HandleFailureResponse<string>(result.Message, result.StatusCode);
                return Ok(result);
            }
            catch (Exception ex) { return Error(nameof(GetCatalogueById), ex); }
        }

        /// <summary>Add: ProductCatalogId = 0 (Pdf required). Update: ProductCatalogId &gt; 0 (Pdf optional, keeps the existing file).</summary>
        [HttpPost("SaveCatalogue")]
        [ValidateToken]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SaveCatalogue([FromForm] ProductCatalogueFormModel form)
        {
            try
            {
                var request = new ProductCatalogueRequestDO
                {
                    ProductCatalogId = form.ProductCatalogId,
                    Title = form.Title,
                    Description = form.Description,
                    Pdf = ToUpload(form.Pdf)
                };
                var result = await cataloguebal.SaveCatalogue(request);
                if (!result.Success) return HandleFailureResponse<string>(result.Message, result.StatusCode);
                return Ok(result);
            }
            catch (Exception ex) { return Error(nameof(SaveCatalogue), ex); }
        }

        [HttpPost("DeleteCatalogue")]
        [ValidateToken]
        public IActionResult DeleteCatalogue([FromBody] ProductCatalogueIdRequestDO request)
        {
            try
            {
                var result = cataloguebal.DeleteCatalogue(request?.ProductCatalogId ?? 0);
                if (!result.Success) return HandleFailureResponse<string>(result.Message, result.StatusCode);
                return Ok(result);
            }
            catch (Exception ex) { return Error(nameof(DeleteCatalogue), ex); }
        }

        [HttpPost("ProductCataloguedownload")]
        public IActionResult SaveDigitizationTestDetails([FromBody] ProductCataloguedownloadRequestDo requestdata)
        {
            int UserId = 0;
            int.TryParse(HttpContext.Items["UserId"]?.ToString(), out UserId);

            try
            {
                if (requestdata == null )
                {
                    LoggerDAL.FnStoreErrorLog("ProductCatalogueController", "ProductCataloguedownload", "", "",
                        "");

                    return BadRequest(ApiResponse<object>.FailureResponse("Invalid Productcatalog  data."));
                }

                ProductCataloguedownloadResponseDO result = cataloguebal.ProductCataloguedownload(requestdata);

                if (!result.Success)
                {
                    LoggerDAL.FnStoreErrorLog("ProductCataloguedownloadController", "ProductCataloguedownload", result.Message, "", "");

                    return HandleFailureResponse<string>(result.Message, result.StatusCode);
                }

                     return Ok(result);
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog("ProductCatalogueController", "ProductCataloguedownload", "Failed to download Product Catalogue due to an exception.",
                    ex.StackTrace, ex.Message);

                return StatusCode(
                    500,
                    ApiResponse<ProductCataloguedownloadResponseDO>.FailureResponse(
                        "Failed to download Product Catalogue due to an exception."));
            }
        }

        [HttpPost("ProductCatalogdownloadget")]
        [ValidateToken]
        public IActionResult GetDigitizationPendingCases([FromBody] ProductCatalogdownloadgetRequestDO requestData)
        {
            int UserId = 0;
            int.TryParse(HttpContext.Items["UserId"]?.ToString(), out UserId);

            try
            {
           
                if (requestData == null)
                {
                    LoggerDAL.FnStoreErrorLog("ProductCatalogdownloadgetController", "ProductCatalogdownloadget", "Invalid request data.", "", "");

                    return BadRequest(ApiResponse<object>.FailureResponse("Invalid request data."));
                }


                ProductCatalogdownloadgetResponseDO result = cataloguebal.ProductCatalogdownloadget(requestData);

                if (!result.Success)
                {
                    LoggerDAL.FnStoreErrorLog("ProductCatalogdownloadgetController", "ProductCatalogdownloadget", result.Message, "", "");
                    return HandleFailureResponse<string>(result.Message, result.StatusCode);
                }
               return Ok(result);
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog("ProductCatalogdownloadgetController", "ProductCatalogdownloadget",
                    "Failed to get Product Catalog downloads due to an exception.", ex.StackTrace, ex.Message);

                return StatusCode(500, ApiResponse<ProductCatalogdownloadgetResponseDO>
                    .FailureResponse("Failed to get Product Catalog downloads due to an exception."));
            }
        }
        private IActionResult Error(string method, Exception ex)
        {
            string message = "An error occurred while processing the catalogue request.";
            LoggerDAL.FnStoreErrorLog("ProductCatalogueController", method, message, ex.StackTrace, ex.Message, CurrentUserName);
            return StatusCode(500, ApiResponse<object>.FailureResponse(message));
        }
    }
}
