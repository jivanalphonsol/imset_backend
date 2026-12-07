using System.Data;
using DataAccessLayer.Log;
using DataObject;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
    public class LeadDAL
    {
        private const string Remark = "Error while returning data from stored procedure";

        /// <summary>Lead listing procedures take a single @type (alpha.leadgenerationdata / Lead_Home_page / leadgenerationdata).</summary>
        public List<Dictionary<string, object>> GetLeadRows(string storedProcedure, string type)
        {
            try
            {
                getConvertedData convert = new getConvertedData();
                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(DataClass.GetParameter("@type", type));
                return convert.getrows(DataClass.getreaderFromSPWithParm(p, storedProcedure));
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog(nameof(LeadDAL), nameof(GetLeadRows), Remark + " (" + storedProcedure + ")", ex.StackTrace, ex.Message);
                throw;
            }
        }

        /// <summary>Contact / quick-enquiry lead. Returns true when the procedure reports id = 1.</summary>
        public bool InsertLead(LeadgenerationParam param)
        {
            try
            {
                var outId = DataClass.GetOutputParameter("@id", SqlDbType.Int);
                List<SqlParameter> p = new List<SqlParameter>
                {
                    DataClass.GetParameter("@type", param.Type),
                    DataClass.GetParameter("@customername", param.CustomerName),
                    DataClass.GetParameter("@customeremail", param.CustomerEmailID),
                    DataClass.GetParameter("@customermobileno", param.customerMobileNo),
                    DataClass.GetParameter("@message", param.Message),
                    DataClass.GetParameter("@subject", param.CustomerSubject),
                    DataClass.GetParameter("@source", param.Source),
                    DataClass.GetOutputParameter("@massage", SqlDbType.VarChar, 100),
                    outId
                };
                DataClass.ExecuteNonQuery("leadgenerationdata", p);
                return Convert.ToInt32(outId.Value) == 1;
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog(nameof(LeadDAL), nameof(InsertLead), Remark, ex.StackTrace, ex.Message);
                throw;
            }
        }

        /// <summary>Quotation lead from the home / services pages.</summary>
        public bool InsertLeadHomepage(LeadgenerationParamHome param)
        {
            try
            {
                var outId = DataClass.GetOutputParameter("@id", SqlDbType.Int);
                var outMsg = DataClass.GetOutputParameter("@massage", SqlDbType.VarChar, 100);
                List<SqlParameter> p = new List<SqlParameter>
                {
                    DataClass.GetParameter("@type", param.Type),
                    DataClass.GetParameter("@source", param.Source),
                    DataClass.GetParameter("@Companyname", param.Companyname),
                    DataClass.GetParameter("@customername", param.Contactname),
                    DataClass.GetParameter("@customeremail", param.CustomerEmailID),
                    DataClass.GetParameter("@customermobilenumber", param.customerMobileNo),
                    DataClass.GetParameter("@message", param.Message),
                    DataClass.GetParameter("@Equipment_Id", param.ProductType),
                    DataClass.GetParameter("@Product_BUY_Type_Id", param.Buytype),
                    DataClass.GetParameter("@Quantity_Id", param.Quantity),
                    outMsg,
                    outId
                };
                DataClass.ExecuteNonQuery("[alpha].[leadgenerationdata]", p);
                var idValue = outId.Value;
                var messageValue = outMsg.Value;
                if (outId.Value == null || outId.Value == DBNull.Value)

                {
                    // The procedure ran but never set @id: log what it said instead of crashing on the cast.
                    LoggerDAL.FnStoreErrorLog(nameof(LeadDAL), nameof(InsertLeadHomepage),
                        "Procedure returned NULL @id. @massage = " + (outMsg.Value == DBNull.Value ? "NULL" : outMsg.Value), "", "");
                    return false;
                }
                return Convert.ToInt32(outId.Value) == 1;
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog(nameof(LeadDAL), nameof(InsertLeadHomepage), Remark, ex.StackTrace, ex.Message);
                throw;
            }
        }
    }
}
