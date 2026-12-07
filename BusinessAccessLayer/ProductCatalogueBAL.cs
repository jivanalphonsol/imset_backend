using System.Text.RegularExpressions;
using BusinessAccessLayer.Helpers;
using DataAccessLayer;
using DataAccessLayer.Log;
using DataObject;

namespace BusinessAccessLayer
{
    /// <summary>Rules from AddProductCatalogue.aspx, ViewProductCatalogue.aspx and the catalogue list/download on Index.aspx.</summary>
    public class ProductCatalogueBAL
    {
        ProductCatalogueDAL cataloguedal = new ProductCatalogueDAL();

        private const int MaxBytes = 10 * 1024 * 1024;
        private const string PdfFolder = "ProductCatalogues";

        private const string Source = "imset.co.in";

        public ProductCatalogueListResponseDO GetCatalogueList()
        {
            var r = new ProductCatalogueListResponseDO();
            try
            {
                r.CatalogueList = cataloguedal.GetCatalogueList();
                r.Success = true; r.StatusCode = 200; r.Message = "Catalogue list fetched successfully";
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog("ProductCatalogueBAL", nameof(GetCatalogueList), "Error while returning data from Business Layer", ex.StackTrace, ex.Message);
                r.StatusCode = 500; r.Message = "Error loading catalogue list.";
            }
            return r;
        }

        public ProductCatalogueListResponseDO GetCatalogueById(int id)
        {
            var r = new ProductCatalogueListResponseDO();
            try
            {
                if (id <= 0) { r.StatusCode = 400; r.Message = "Invalid record ID."; return r; }

                var item = cataloguedal.GetCatalogueById(id);
                if (item == null) { r.StatusCode = 404; r.Message = "Record not found."; return r; }

                r.CatalogueList = new List<ProductCatalogueDataDO> { item };
                r.Success = true; r.StatusCode = 200; r.Message = "Catalogue fetched successfully";
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog("ProductCatalogueBAL", nameof(GetCatalogueById), "Error while returning data from Business Layer", ex.StackTrace, ex.Message);
                r.StatusCode = 500; r.Message = "Error loading record.";
            }
            return r;
        }

        public ProductCataloguedownloadResponseDO ProductCataloguedownload(ProductCataloguedownloadRequestDo requestData)
        {
            ProductCataloguedownloadResponseDO response = new ProductCataloguedownloadResponseDO();

            try
            {
                List<ProductCataloguedownloadResponseDO> list = cataloguedal.ProductCataloguedownload(requestData);

                if (list.Count > 0)
                {
                    response = list[0];
                }
                else
                {
                    response.Success = false;
                    response.Message = "No response received from database.";
                    response.StatusCode = 400;
                }
            }
            catch (Exception ex)
            {
                string remark = "Error while returning data from Business Layer";

                LoggerDAL.FnStoreErrorLog("DigitizationBAL", "SaveDigitizationTestDetails", remark, ex.StackTrace, ex.Message);

                response.Success = false;
                response.Message = "Failed to save Digitization Test Details.";
                response.StatusCode = 500;
            }

            return response;
        }

        public ProductCatalogdownloadgetResponseDO ProductCatalogdownloadget(ProductCatalogdownloadgetRequestDO request)
        {
            ProductCatalogdownloadgetResponseDO response = new ProductCatalogdownloadgetResponseDO();

            try
            {
                List<ProductCatalogdownloadgetDO> list = cataloguedal.ProductCatalogdownloadget(request);

                if (list.Count > 0)
                {
                    response.TotalRecords = list.First().TotalRecords;
                    response.ProductCatalogdownloadlist = list;
                    response.StatusCode = 200;
                    response.Success = true;
                    response.Message = "Product Catalog downloads List retrieved successfully.";
                }
                else
                {
                    response.StatusCode = 404;
                    response.Success = false;
                    response.Message = "No Product Catalog downloads List found.";
                }
            }
            catch (Exception ex)
            {
                string remark = "Error while returning data from Business Layer";

                LoggerDAL.FnStoreErrorLog("ProductCatalogdownloadgetBAL", "ProductCatalogdownloadget", remark, ex.StackTrace, ex.Message);

            }

            return response;
        }
        public async Task<CommonResponseDO> SaveCatalogue(ProductCatalogueRequestDO input)
        {
            try
            {
                if (input == null || string.IsNullOrWhiteSpace(input.Title)) return Bad("Title is required.");

                int id = input.ProductCatalogId;
                bool hasFile = input.Pdf != null && input.Pdf.Length > 0;
                if (id < 0) return Bad("Invalid record ID.");
                if (id == 0 && !hasFile) return Bad("Please select a PDF file.");

                string pdfFileName = null;
                string pdfPath = null;

                if (hasFile)
                {
                    if (!string.Equals(Path.GetExtension(input.Pdf.FileName), ".pdf", StringComparison.OrdinalIgnoreCase))
                        return Bad("Only PDF files are allowed.");
                    if (input.Pdf.Length > MaxBytes)
                        return Bad("File size must be 10 MB or less.");

                    string safeName = Regex.Replace(Path.GetFileNameWithoutExtension(input.Pdf.FileName), @"[^a-zA-Z0-9 \-_().]", "");
                    if (string.IsNullOrWhiteSpace(safeName)) safeName = "Catalogue";
                    pdfFileName = safeName + ".pdf";

                    // unique name so uploads never overwrite existing catalogues
                    string uniqueName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + pdfFileName;
                    pdfPath = await FileStorageHelper.SaveAsync(PdfFolder, uniqueName, input.Pdf.Content);
                }

                cataloguedal.SaveCatalogue(id, input.Title.Trim(), input.Description?.Trim(), pdfFileName, pdfPath);
                return new CommonResponseDO
                {
                    Success = true,
                    StatusCode = 200,
                    Message = id == 0 ? "Catalogue added successfully." : "Catalogue updated successfully."
                };
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog("ProductCatalogueBAL", nameof(SaveCatalogue), "Error while returning data from Business Layer", ex.StackTrace, ex.Message);
                return new CommonResponseDO { Success = false, StatusCode = 500, Message = "Unable to save the catalogue. Please try again." };
            }
        }

        public CommonResponseDO DeleteCatalogue(int id)
        {
            try
            {
                if (id <= 0) return Bad("Invalid record ID.");
                return cataloguedal.DeleteCatalogue(id)
                    ? new CommonResponseDO { Success = true, StatusCode = 200, Message = "Record deleted successfully." }
                    : new CommonResponseDO { Success = false, StatusCode = 404, Message = "Record not found or already deleted." };
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog("ProductCatalogueBAL", nameof(DeleteCatalogue), "Error while returning data from Business Layer", ex.StackTrace, ex.Message);
                return new CommonResponseDO { Success = false, StatusCode = 500, Message = "Error deleting record." };
            }
        }

        /// <summary>Resolves a stored catalogue PDF to its physical path (was Index.DownloadFile).</summary>
        public ProductCatalogueDownloadResponseDO GetDownloadPath(string fileName)
        {
            string path = string.IsNullOrWhiteSpace(fileName) ? null : FileStorageHelper.FindFile(PdfFolder, fileName);
            return path == null
                ? new ProductCatalogueDownloadResponseDO { Success = false, StatusCode = 404, Message = "File not found." }
                : new ProductCatalogueDownloadResponseDO { Success = true, StatusCode = 200, Message = "OK", PhysicalPath = path };
        }

        private static CommonResponseDO Bad(string m) => new CommonResponseDO { Success = false, StatusCode = 400, Message = m };
    }
}
