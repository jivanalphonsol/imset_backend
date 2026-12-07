using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using DataAccessLayer;
using DataAccessLayer.Log;
using Microsoft.IdentityModel.Tokens;

namespace BusinessAccessLayer
{
    /// <summary>JWT creation/validation (same shape as Health_360's AuthTokenBAL; replaces IMSET's Session["UserName"]).</summary>
    public class AuthTokenBAL
    {
        private static readonly string jwtKey;
        private static readonly int jwtExpireMinutes;

        static AuthTokenBAL()
        {
            jwtKey = AppConfig.Configuration["JwtSettings:Key"];
            jwtExpireMinutes = int.TryParse(AppConfig.Configuration["JwtSettings:ExpireMinutes"], out int minutes) ? minutes : 60;
        }

        /// <summary>Fails fast at startup when the signing key is missing or too short.</summary>
        public static void EnsureConfigured()
        {
            if (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.Length < 32)
                throw new InvalidOperationException("JwtSettings:Key must be set to a random secret of at least 32 characters.");
        }

        public static string GenerateJwtToken(string userName, string userFullName, out DateTime expiresAtUtc)
        {
            expiresAtUtc = DateTime.UtcNow.AddMinutes(jwtExpireMinutes);
            try
            {
                var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
                var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

                var claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, userName),
                    new Claim("user_name", userName),
                    new Claim("full_name", userFullName ?? ""),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                };

                var token = new JwtSecurityToken(claims: claims, expires: expiresAtUtc, signingCredentials: credentials);
                return new JwtSecurityTokenHandler().WriteToken(token);
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog("AuthTokenBAL", "GenerateJwtToken", "Error generating JWT token.", ex.StackTrace, ex.Message);
                return null;
            }
        }

        /// <summary>Returns [ "true"|"false", errorMessage ].</summary>
        public static List<string> CheckValidToken(string authorizationHeader)
        {
            List<string> output = new List<string>();

            if (string.IsNullOrEmpty(authorizationHeader))
            {
                output.Add("false");
                output.Add("Authorization header is missing.");
                return output;
            }

            try
            {
                if (!AuthenticationHeaderValue.TryParse(authorizationHeader, out var headerValue) ||
                    string.IsNullOrWhiteSpace(headerValue.Parameter))
                {
                    output.Add("false");
                    output.Add("Invalid Authorization header format.");
                    return output;
                }

                bool isValid = ValidateCurrentToken(headerValue.Parameter);
                output.Add(isValid ? "true" : "false");
                output.Add(isValid ? "" : "Invalid or expired token.");
            }
            catch (Exception ex)
            {
                output.Add("false");
                output.Add("Error while validating token: " + ex.Message);
                LoggerDAL.FnStoreErrorLog("AuthTokenBAL", "CheckValidToken", "Error while validating token.", ex.StackTrace, ex.Message);
            }
            return output;
        }

        public static bool ValidateCurrentToken(string token)
        {
            try
            {
                var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
                new JwtSecurityTokenHandler().ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = securityKey,
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken _);
                return true;
            }
            catch
            {
                return false; // expired / tampered tokens are expected; not logged as errors
            }
        }

        public static string GetUserNameFromToken(string authorizationHeader)
        {
            try
            {
                if (!AuthenticationHeaderValue.TryParse(authorizationHeader, out var headerValue) ||
                    string.IsNullOrWhiteSpace(headerValue.Parameter))
                    return null;

                var jwt = new JwtSecurityTokenHandler().ReadJwtToken(headerValue.Parameter);
                return jwt.Claims.FirstOrDefault(c => c.Type == "user_name")?.Value;
            }
            catch
            {
                return null;
            }
        }
    }
}
