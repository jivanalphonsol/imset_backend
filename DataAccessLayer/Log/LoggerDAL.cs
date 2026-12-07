using System.Text;

namespace DataAccessLayer.Log
{
    /// <summary>
    /// Error logger with the same call signature as Health_360's LoggerDAL.FnStoreErrorLog.
    /// IMSET logged to daily files (ErrorFile/ErrorFile_dd_MM_yyyy.txt), so that behaviour is kept
    /// instead of calling a stored procedure that Imset's database does not have.
    /// </summary>
    public static class LoggerDAL
    {
        private static readonly object Gate = new object();
        private static string _folder = Path.Combine(AppContext.BaseDirectory, "ErrorFile");

        public static void Initialize(string folder)
        {
            if (!string.IsNullOrWhiteSpace(folder)) _folder = folder;
        }

        public static void FnStoreErrorLog(string controller_name, string function_name, string message, string stackTrace, string errorDescription, string userName = "")
        {
            try
            {
                Directory.CreateDirectory(_folder);
                string file = Path.Combine(_folder, "ErrorFile_" + DateTime.Now.ToString("dd_MM_yyyy") + ".txt");
                var sb = new StringBuilder();
                sb.AppendLine(controller_name + "." + function_name);
                sb.AppendLine("----------------------------" + DateTime.Now + "--------------------------------------------------");
                if (!string.IsNullOrEmpty(userName)) sb.AppendLine("User: " + userName);
                sb.AppendLine("Message: " + message);
                if (!string.IsNullOrEmpty(errorDescription)) sb.AppendLine("Error: " + errorDescription);
                if (!string.IsNullOrEmpty(stackTrace)) sb.AppendLine(stackTrace);
                sb.AppendLine();
                lock (Gate)
                {
                    File.AppendAllText(file, sb.ToString(), Encoding.UTF8);
                }
            }
            catch
            {
                // Logging must never throw.
            }
        }
    }
}
