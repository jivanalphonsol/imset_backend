using System.Net.Mail;

namespace BusinessAccessLayer.Helpers
{
    public static class CommonUtilities
    {
        /// <summary>was Imset.Model.CommonUtilities.IsEmailIdValid</summary>
        public static bool IsEmailIdValid(string emailAddress)
        {
            try
            {
                _ = new MailAddress(emailAddress ?? string.Empty);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
