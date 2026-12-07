using DataAccessLayer.Log;
using DataObject;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
    public class DropdownDAL
    {
        /// <summary>Generic Id/DisplayText lookup (was AddContent.GetAnyDropdownvalue / GetTagitem).</summary>
        public List<DropdownDO> GetDropdown(string storedProcedure, string type)
        {
            try
            {
                getConvertedData convert = new getConvertedData();
                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(DataClass.GetParameter("@Type", type));
                return convert.getdata<DropdownDO>(DataClass.getreaderFromSPWithParm(p, storedProcedure));
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog(nameof(DropdownDAL), nameof(GetDropdown), "Error while returning data from stored procedure (" + storedProcedure + ", " + type + ")", ex.StackTrace, ex.Message);
                throw;
            }
        }
    }
}
