namespace DataObject
{
    /// <summary>Login request (was Imset.Model.LoginParam).</summary>
    public class LoginDO
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    /// <summary>Row returned by stored procedure alpha.UserLoginDetails (columns: Result, userfullname).</summary>
    public class UserLoginDataDO
    {
        public string Result { get; set; }
        public string UserFullName { get; set; }
    }

    public class LoginResponseDO
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public string Token { get; set; }
        public DateTime? ExpiresAtUtc { get; set; }
        public string UserName { get; set; }
        public string UserFullName { get; set; }
    }
}
