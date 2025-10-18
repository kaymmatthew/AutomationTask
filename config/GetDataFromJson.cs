using Microsoft.Extensions.Configuration;

namespace AutomationTask.Config
{
    public class GetDataFromJson
    {
        private static IConfigurationRoot? _config;

        public GetDataFromJson()
        {
            var builder = new ConfigurationBuilder();
            builder.SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("env.json");

            _config = builder.Build();
        }
        public static string GetTestDevLabUrl => _config!["env:testDevLab"]!;
    }
}