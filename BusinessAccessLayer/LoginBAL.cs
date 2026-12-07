using DataAccessLayer;
using DataAccessLayer.Log;
using DataObject;

namespace BusinessAccessLayer
{
    /// <summary>was Login.aspx.cs btnLogin_Click</summary>
    public class LoginBAL
    {
        LoginDAL logindal = new LoginDAL();

        public LoginResponseDO UserDetails(LoginDO login)
        {
            LoginResponseDO response = new LoginResponseDO();
            try
            {
                if (login == null || string.IsNullOrEmpty(login.Username) || string.IsNullOrEmpty(login.Password))
                {
                    response.StatusCode = 400;
                    response.Message = "Please enter UserName and Password.";
                    return response;
                }

                List<UserLoginDataDO> rows = logindal.CheckUser(login);
                if (rows.Count == 0 || rows[0].Result != "Success")
                {
                    response.StatusCode = 401;
                    response.Message = "Please enter valid UserName and Password.";
                    return response;
                }

                string token = AuthTokenBAL.GenerateJwtToken(login.Username, rows[0].UserFullName, out DateTime expires);
                if (string.IsNullOrEmpty(token))
                {
                    response.StatusCode = 500;
                    response.Message = "Login failed !";
                    return response;
                }

                response.Success = true;
                response.StatusCode = 200;
                response.Message = "Login successful.";
                response.Token = token;
                response.ExpiresAtUtc = expires;
                response.UserName = login.Username;
                response.UserFullName = rows[0].UserFullName;
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog("LoginBAL", "UserDetails", "Error while returning data from Business Layer", ex.StackTrace, ex.Message);
                response.Success = false;
                response.StatusCode = 500;
                response.Message = "Login failed !";
            }
            return response;
        }
    }
}
