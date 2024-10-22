using Microsoft.Extensions.Configuration;

namespace CognyWorker.Models
{
    public static class AppSettings
    {
        public static string CognyTriggerTime = "QuartzSchedule:CognyTriggerTime";
        public static string CultureTriggerTime = "QuartzSchedule:CultureTriggerTime";
        public static string SkoreTriggerTime = "QuartzSchedule:SkoreTriggerTime";
        public static string QultureSecret = "Qulture:secretKey";
        public static string BaseUrl = "Qulture:baseUrl";


        public static string GetValue(string key)
        {
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();
            string? value = configuration.GetSection(key).Value;
            return value;
        }
        public static IConfigurationRoot GetValue()
        {
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();
    
            return configuration;
        }
    }
}
