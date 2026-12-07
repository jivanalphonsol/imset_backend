using System.Xml.Linq;

namespace DataObject
{
    /// <summary>Row of the product catalogue stored procedures (names mirror the DB columns).</summary>
    public class ProductCatalogueDataDO
    {
        public int ProductCatalog_Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string PdfFile { get; set; }
        public string PdfFileName { get; set; }
        public DateTime? Created_Date { get; set; }
    }

    public class ProductCatalogueRequestDO
    {
        public int ProductCatalogId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public UploadedFileDO Pdf { get; set; }
    }

    public class ProductCataloguedownloadRequestDo
    {
        public string name { get; set; }
        public string companyinstituteName { get; set; }
        public string emailid { get; set; }
        public string mobilenumber { get; set; }
        public string city { get; set; }
        public int insertedby { get; set; }
        public string source { get; set; }

    }

    public class ProductCataloguedownloadResponseDO
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
        
    }

    public class ProductCatalogueIdRequestDO
    {
        public int ProductCatalogId { get; set; }
    }

    public class ProductCatalogdownloadgetRequestDO
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string type { get; set; }
    }

    public class ProductCatalogdownloadgetDO
    {
        public int downloadId { get; set; }
        public string name { get; set; }
        public string companyinstituteName { get; set; }
        public string emailid { get; set; }
        public string mobilenumber { get; set; }
        public string city { get; set; }
        public string inserteddate { get; set; }
        public int insertedby { get; set; }
        public int updatedby { get; set; }
        public string updateddate { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public string source {get; set; }
    }

    public class ProductCatalogdownloadgetResponseDO
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public List<ProductCatalogdownloadgetDO> ProductCatalogdownloadlist { get; set; } = new List<ProductCatalogdownloadgetDO>();
    }


    public class ProductCatalogueListResponseDO
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
       
        public List<ProductCatalogueDataDO> CatalogueList { get; set; } = new List<ProductCatalogueDataDO>();
    }

    public class ProductCatalogueDownloadResponseDO
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public string PhysicalPath { get; set; }
    }
}
