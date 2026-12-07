using DataAccessLayer.Log;
using DataObject;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
    public class LoginDAL
    {
        /// <summary>alpha.UserLoginDetails (was Imset.Model.LoginDetails.CheckUser).</summary>
        public List<UserLoginDataDO> CheckUser(LoginDO login)
        {
            try
            {
                getConvertedData convert = new getConvertedData();
                List<SqlParameter> p = new List<SqlParameter>();
                p.Add(DataClass.GetParameter("@type", "GetUserDetails"));
                p.Add(DataClass.GetParameter("@username", login.Username));
                p.Add(DataClass.GetParameter("@password", login.Password));
                return convert.getdata<UserLoginDataDO>(DataClass.getreaderFromSPWithParm(p, "alpha.UserLoginDetails"));
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog(nameof(LoginDAL), nameof(CheckUser), "Error while returning data from stored procedure", ex.StackTrace, ex.Message);
                throw;
            }
        }
    }
}
