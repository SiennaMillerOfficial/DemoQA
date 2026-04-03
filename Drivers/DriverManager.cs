using OpenQA.Selenium;
using DemoQA.AutomationFramework.Configuration;

namespace DemoQA.AutomationFramework.Drivers
{
    public class DriverManager
    {
        private static IWebDriver? _driver;
        private static readonly object _lock = new object();

        public static IWebDriver Driver
        {
            get
            {
                if (_driver == null)
                {
                    lock (_lock)
                    {
                        if (_driver == null)
                        {
                            InitializeDriver();
                        }
                    }
                }
                return _driver!;
            }
        }

        private static void InitializeDriver()
        {
            var config = ConfigurationManager.Instance;
            _driver = DriverFactory.CreateDriver(config.GetBrowser(), config.IsHeadless());
            
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(config.GetImplicitWait());
            _driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(config.GetPageLoadTimeout());
            _driver.Manage().Window.Maximize();
        }

        public static void QuitDriver()
        {
            if (_driver != null)
            {
                _driver.Quit();
                _driver.Dispose();
                _driver = null;
            }
        }
    }
}
