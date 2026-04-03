using Newtonsoft.Json.Linq;

namespace DemoQA.AutomationFramework.Configuration
{
    public class ConfigurationManager
    {
        private static ConfigurationManager? _instance;
        private readonly JObject _configData;
        private static readonly object _lock = new object();

        private ConfigurationManager()
        {
            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configuration", "appsettings.json");
            string jsonContent = File.ReadAllText(configPath);
            _configData = JObject.Parse(jsonContent);
        }

        public static ConfigurationManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new ConfigurationManager();
                        }
                    }
                }
                return _instance;
            }
        }

        public string GetBaseUrl() => _configData["AppSettings"]?["BaseUrl"]?.ToString() ?? "https://demoqa.com";
        public string GetBrowser() => _configData["AppSettings"]?["Browser"]?.ToString() ?? "Chrome";
        public int GetImplicitWait() => _configData["AppSettings"]?["ImplicitWait"]?.Value<int>() ?? 10;
        public int GetExplicitWait() => _configData["AppSettings"]?["ExplicitWait"]?.Value<int>() ?? 20;
        public int GetPageLoadTimeout() => _configData["AppSettings"]?["PageLoadTimeout"]?.Value<int>() ?? 30;
        public bool IsHeadless() => _configData["AppSettings"]?["Headless"]?.Value<bool>() ?? false;
        public bool TakeScreenshotOnFailure() => _configData["AppSettings"]?["TakeScreenshotOnFailure"]?.Value<bool>() ?? true;

        public string GetTestData(string key)
        {
            return _configData["TestData"]?["DefaultUser"]?[key]?.ToString() ?? string.Empty;
        }
    }
}
