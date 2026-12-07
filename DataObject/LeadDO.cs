namespace DataObject
{
    // ---------------------------------------------------------------- requests

    /// <summary>Contact page form (was Contact.aspx).</summary>
    public class ContactLeadDO
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string MobileNo { get; set; }
        public string Message { get; set; }
    }

    /// <summary>Quick enquiry form on the landing page (was Index.aspx; no captcha).</summary>
    public class QuickLeadDO
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string MobileNo { get; set; }
        public string Message { get; set; }
    }

    /// <summary>Request-a-quote form (was Home.aspx / Services.aspx / Site1.Master).</summary>
    public class QuotationLeadDO
    {
        public string CompanyName { get; set; }
        public string ContactName { get; set; }
        public string Email { get; set; }
        public string MobileNo { get; set; }
        public string EquipmentId { get; set; }
        public string BuyTypeId { get; set; }
        public string QuantityId { get; set; }
        public string Message { get; set; }
    }

    public class LeadListRequestDO
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }

    // ---------------------------------------------------------------- DAL parameters (were LeadgenerationParam / LeadgenerationParamHome)

    public class LeadgenerationParam
    {
        public string Type { get; set; }
        public string CustomerName { get; set; }
        public string customerMobileNo { get; set; }
        public string CustomerEmailID { get; set; }
        public string CustomerSubject { get; set; }
        public string Message { get; set; }
        public string Source { get; set; }
    }

    public class LeadgenerationParamHome
    {
        public string Companyname { get; set; }
        public string Contactname { get; set; }
        public string customerMobileNo { get; set; }
        public string CustomerEmailID { get; set; }
        public string Message { get; set; }
        public string Source { get; set; }
        public string Quantity { get; set; }
        public string ProductType { get; set; }
        public string Buytype { get; set; }
        public string Type { get; set; }
    }

    // ---------------------------------------------------------------- responses

    public class LeadResponseDO
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
    }

    public class LeadListResponseDO
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }

        /// <summary>Rows keyed by DB column name (the lead stored procedures' columns are not fixed in code).</summary>
        public List<Dictionary<string, object>> LeadList { get; set; } = new List<Dictionary<string, object>>();
    }

    public class LeadExportResponseDO
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public string FileName { get; set; }
        public byte[] FileBytes { get; set; }
    }
}
