using System.Data;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using BusinessAccessLayer.Helpers;
using DataAccessLayer;
using DataAccessLayer.Log;
using DataObject;

namespace BusinessAccessLayer
{
    /// <summary>Lead rules from Contact.aspx, Index.aspx, Home.aspx / Services.aspx / Site1.Master and ViewLeadgeneration.aspx.</summary>
    public class LeadBAL
    {
        LeadDAL leaddal = new LeadDAL();

        private const string Source = "imset.co.in";
        private const string SuccessMessage = "We have registered your request. We will get back to you As Soon As Possible";
        private const string GlitchMessage = "Due to some technical glitch we are not able to register your request. Please try after some time.";
        private static readonly Regex DisallowedMessageChars = new Regex(@"[^a-zA-Z0-9\s.,]", RegexOptions.Compiled);

        private static LeadResponseDO Bad(string message) => new LeadResponseDO { Success = false, StatusCode = 400, Message = message };
        private static LeadResponseDO Fail() => new LeadResponseDO { Success = false, StatusCode = 500, Message = GlitchMessage };
        private static LeadResponseDO Ok(string message) => new LeadResponseDO { Success = true, StatusCode = 200, Message = message };

        // ------------------------------------------------------------ Contact.aspx

        public LeadResponseDO SubmitContactLead(ContactLeadDO request)
        {
            try
            {
                if (request == null) return Bad("Invalid request.");

                if (string.IsNullOrWhiteSpace(request.FirstName)) return Bad("Name cannot be blank");
                if (string.IsNullOrWhiteSpace(request.MobileNo)) return Bad("Contact No cannot be blank");
                if (string.IsNullOrWhiteSpace(request.Email)) return Bad("Email Id cannot be blank");
                if (!CommonUtilities.IsEmailIdValid(request.Email)) return Bad("Please enter valid email id");

                // spam trap kept from the original: pretend success, store nothing
                if (request.FirstName.Contains("Henry", StringComparison.OrdinalIgnoreCase))
                    return Ok(SuccessMessage);

                var param = new LeadgenerationParam
                {
                    CustomerName = request.FirstName.Trim() + " " + (request.LastName?.Trim() ?? ""),
                    CustomerEmailID = request.Email.Trim(),
                    customerMobileNo = request.MobileNo.Trim(),
                    Message = request.Message?.Trim(),
                    Source = Source,
                    Type = "AddData"
                };
                return leaddal.InsertLead(param) ? Ok("Success") : Fail();
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog("LeadBAL", "SubmitContactLead", "Error while returning data from Business Layer", ex.StackTrace, ex.Message);
                return Fail();
            }
        }

        // ------------------------------------------------------------ Index.aspx (quick enquiry)

        public LeadResponseDO SubmitQuickLead(QuickLeadDO request)
        {
            try
            {
                if (request == null) return Bad("Invalid request.");
                if (string.IsNullOrEmpty(request.Name)) return Bad("Name cannot be blank");
                if (string.IsNullOrEmpty(request.MobileNo)) return Bad("Contact No cannot be blank");
                if (string.IsNullOrEmpty(request.Email)) return Bad("Email Id cannot be blank");
                if (!CommonUtilities.IsEmailIdValid(request.Email)) return Bad("Please enter valid email id");

                if (request.Name.Contains("Henry"))
                    return Ok(SuccessMessage);

                var param = new LeadgenerationParam
                {
                    CustomerName = request.Name,
                    customerMobileNo = request.MobileNo,
                    CustomerEmailID = request.Email,
                    Message = request.Message,
                    Source = Source,
                    Type = "AddData"
                };
                return leaddal.InsertLead(param) ? Ok(SuccessMessage) : Fail();
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog("LeadBAL", "SubmitQuickLead", "Error while returning data from Business Layer", ex.StackTrace, ex.Message);
                return Fail();
            }
        }

        // ------------------------------------------------------------ Home.aspx / Services.aspx / Site1.Master (quotation)

        public LeadResponseDO SubmitQuotationLead(QuotationLeadDO request)
        {
            try
            {
                if (request == null) return Bad("Invalid request.");
                if (!long.TryParse(request.MobileNo?.Trim(), out _))
                    return Bad("Please Enter Valid mobile number");
                if (DisallowedMessageChars.IsMatch(request.Message?.Trim() ?? ""))
                    return Bad("Special character not allow");

                var param = new LeadgenerationParamHome
                {
                    Companyname = request.CompanyName?.Trim(),
                    Contactname = request.ContactName?.Trim(),
                    CustomerEmailID = request.Email?.Trim(),
                    customerMobileNo = request.MobileNo.Trim(),
                    Quantity = request.QuantityId,
                    ProductType = request.EquipmentId,
                    Buytype = request.BuyTypeId,
                    Message = request.Message?.Trim(),
                    Type = "InsertLead",
                    Source = Source
                };
                return leaddal.InsertLeadHomepage(param) ? Ok(SuccessMessage) : Fail();
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog("LeadBAL", "SubmitQuotationLead", "Error while returning data from Business Layer", ex.StackTrace, ex.Message);
                return Fail();
            }
        }

        // ------------------------------------------------------------ ViewLeadgeneration.aspx

        public LeadListResponseDO GetContactLeads()
        {
            LeadListResponseDO response = new LeadListResponseDO();
            try
            {
                response.LeadList = leaddal.GetLeadRows("alpha.leadgenerationdata", "GetDataImset");
                response.TotalCount = response.LeadList.Count;
                response.Success = true;
                response.StatusCode = 200;
                response.Message = "Contact leads fetched successfully";
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog("LeadBAL", "GetContactLeads", "Error while returning data from Business Layer", ex.StackTrace, ex.Message);
                response.StatusCode = 500;
                response.Message = "Error while fetching contact leads.";
            }
            return response;
        }

        public LeadListResponseDO GetQuotationLeads(LeadListRequestDO input)
        {
            LeadListResponseDO response = new LeadListResponseDO();
            try
            {
                int pageNumber = input == null || input.PageNumber <= 0 ? 1 : input.PageNumber;
                int pageSize = input == null || input.PageSize <= 0 ? 10 : Math.Min(input.PageSize, 200);

                var all = leaddal.GetLeadRows("Lead_Home_page", "GetLeadData");
                response.LeadList = all.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
                response.TotalCount = all.Count;
                response.PageNumber = pageNumber;
                response.PageSize = pageSize;
                response.TotalPages = (int)Math.Ceiling((double)all.Count / pageSize);
                response.Success = true;
                response.StatusCode = 200;
                response.Message = "Quotation leads fetched successfully";
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog("LeadBAL", "GetQuotationLeads", "Error while returning data from Business Layer", ex.StackTrace, ex.Message);
                response.StatusCode = 500;
                response.Message = "Error while fetching quotation leads.";
            }
            return response;
        }

        public LeadExportResponseDO ExportContactLeads() =>
            Export(nameof(ExportContactLeads), "leadgenerationdata", "GetData", "ImsetContactusLeads.xls");

        public LeadExportResponseDO ExportQuotationLeads() =>
            Export(nameof(ExportQuotationLeads), "Lead_Home_page", "GetLeadData", "ImsetQuotationLeads.xls");

        /// <summary>Same output as the original: a GridView rendered to an HTML table and served as application/ms-excel.</summary>
        private LeadExportResponseDO Export(string method, string storedProcedure, string type, string fileName)
        {
            LeadExportResponseDO response = new LeadExportResponseDO();
            try
            {
                var rows = leaddal.GetLeadRows(storedProcedure, type);
                var sb = new StringBuilder("<table cellspacing=\"0\" rules=\"all\" border=\"1\"><tr>");
                var columns = rows.Count > 0 ? rows[0].Keys.ToList() : new List<string>();
                foreach (var col in columns)
                    sb.Append("<th scope=\"col\">").Append(WebUtility.HtmlEncode(col)).Append("</th>");
                sb.Append("</tr>");
                foreach (var row in rows)
                {
                    sb.Append("<tr>");
                    foreach (var col in columns)
                        sb.Append("<td>").Append(WebUtility.HtmlEncode(Convert.ToString(row[col]))).Append("</td>");
                    sb.Append("</tr>");
                }
                sb.Append("</table>");

                response.FileBytes = Encoding.UTF8.GetBytes(sb.ToString());
                response.FileName = fileName;
                response.Success = true;
                response.StatusCode = 200;
                response.Message = "Export generated.";
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog("LeadBAL", method, "Error while returning data from Business Layer", ex.StackTrace, ex.Message);
                response.StatusCode = 500;
                response.Message = "Error while exporting leads.";
            }
            return response;
        }
    }
}
