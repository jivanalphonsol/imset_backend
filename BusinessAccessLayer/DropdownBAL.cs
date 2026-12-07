using DataAccessLayer;
using DataAccessLayer.Log;
using DataObject;

namespace BusinessAccessLayer
{
    /// <summary>
    /// Dropdown data. In IMSET the quotation dropdown code was repeated in Home.aspx, Services.aspx and Site1.Master;
    /// the stored procedure names are now fixed here instead of being passed in by the page.
    /// </summary>
    public class DropdownBAL
    {
        DropdownDAL dropdowndal = new DropdownDAL();

        private const string LeadProc = "Lead_Home_page";
        private const string BlogProc = "Add_Blog_content";

        public DropdownResponseDO GetEquipmentTypes() => Get(nameof(GetEquipmentTypes), LeadProc, "GetProductName");
        public DropdownResponseDO GetBuyTypes() => Get(nameof(GetBuyTypes), LeadProc, "GetProduct_BUY_Type");
        public DropdownResponseDO GetQuantities() => Get(nameof(GetQuantities), LeadProc, "GetQuantity");
        public DropdownResponseDO GetBlogTags() => Get(nameof(GetBlogTags), BlogProc, "Getddltags");

        private DropdownResponseDO Get(string method, string storedProcedure, string type)
        {
            DropdownResponseDO response = new DropdownResponseDO();
            try
            {
                response.Items = dropdowndal.GetDropdown(storedProcedure, type) ?? new List<DropdownDO>();
                response.Success = true;
                response.StatusCode = 200;
                response.Message = "Dropdown data fetched successfully.";
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog("DropdownBAL", method, "Error while returning data from Business Layer", ex.StackTrace, ex.Message);
                response.Success = false;
                response.StatusCode = 500;
                response.Message = "Error while fetching dropdown data.";
            }
            return response;
        }
    }
}
