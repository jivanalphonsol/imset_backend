using Microsoft.Extensions.Configuration;

namespace DataAccessLayer
{
    /// <summary>
    /// Shared configuration root (appsettings.json + environment variables), loaded once.
    /// Used by DataClass (connection string) and by BAL (JwtSettings, etc.), like Health_360's static config readers.
    /// </summary>
    public static class AppConfig
    {
        public static IConfigurationRoot Configuration { get; } = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();
    }
}
