using OpenQA.Selenium;

namespace DemoQA.AutomationFramework.Utilities
{
    public class ScreenshotHelper
    {
        private readonly IWebDriver _driver;

        public ScreenshotHelper(IWebDriver driver)
        {
            _driver = driver;
        }

        /// <summary>
        /// Take screenshot and save to specified path
        /// </summary>
        public string TakeScreenshot(string screenshotName)
        {
            string screenshotDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", "Screenshots");
            
            if (!Directory.Exists(screenshotDirectory))
            {
                Directory.CreateDirectory(screenshotDirectory);
            }

            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string fileName = $"{screenshotName}_{timestamp}.png";
            string filePath = Path.Combine(screenshotDirectory, fileName);

            ITakesScreenshot screenshotDriver = (ITakesScreenshot)_driver;
            Screenshot screenshot = screenshotDriver.GetScreenshot();
            screenshot.SaveAsFile(filePath);

            return filePath;
        }

        /// <summary>
        /// Get screenshot as base64 string
        /// </summary>
        public string GetScreenshotAsBase64()
        {
            ITakesScreenshot screenshotDriver = (ITakesScreenshot)_driver;
            Screenshot screenshot = screenshotDriver.GetScreenshot();
            return screenshot.AsBase64EncodedString;
        }
    }
}
