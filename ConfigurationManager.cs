using Microsoft.Extensions.Configuration;

namespace RestApiAutomation.Tests
{
    internal class ConfigurationManager
    {
        private static IConfigurationRoot? _configuration;

        public static IConfigurationRoot Configuration
        {
            get
            {
                if (_configuration == null)
                {
                    _configuration = new ConfigurationBuilder()
                        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                        .AddEnvironmentVariables()
                        .Build();
                }
                return _configuration;
            }
        }

        public static string BaseUrl =>
    Configuration["ApiSettings:BaseUrl"]!;

        public static string Token =>
            Configuration["ApiSettings:Token"]!;
    }
}
