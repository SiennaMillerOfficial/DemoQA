using OpenQA.Selenium;
using DemoQA.AutomationFramework.Utilities;
using DemoQA.AutomationFramework.Configuration;

namespace DemoQA.AutomationFramework.Pages
{
    public class BasePage
    {
        protected readonly IWebDriver Driver;
        protected readonly DynamicElementLocator Locator;
        protected readonly WaitHelper Wait;
        protected readonly ElementActions Actions;
        protected readonly ScreenshotHelper Screenshot;

        public BasePage(IWebDriver driver)
        {
            Driver = driver;
            Locator = new DynamicElementLocator(driver);
            Wait = new WaitHelper(driver);
            Actions = new ElementActions(driver);
            Screenshot = new ScreenshotHelper(driver);
        }

        /// <summary>
        /// Navigate to specific URL
        /// </summary>
        public void NavigateTo(string url)
        {
            Driver.Navigate().GoToUrl(url);
        }

        /// <summary>
        /// Get current page URL
        /// </summary>
        public string GetCurrentUrl()
        {
            return Driver.Url;
        }

        /// <summary>
        /// Get page title
        /// </summary>
        public string GetPageTitle()
        {
            return Driver.Title;
        }

        /// <summary>
        /// Refresh current page
        /// </summary>
        public void RefreshPage()
        {
            Driver.Navigate().Refresh();
        }

        /// <summary>
        /// Navigate back
        /// </summary>
        public void NavigateBack()
        {
            Driver.Navigate().Back();
        }

        /// <summary>
        /// Navigate forward
        /// </summary>
        public void NavigateForward()
        {
            Driver.Navigate().Forward();
        }

        /// <summary>
        /// Close advertisement or popups if present
        /// </summary>
        protected void CloseAdsIfPresent()
        {
            try
            {
                // DemoQA sometimes has ads - attempt to close
                By adCloseButton = Locator.ByXPath("//div[contains(@class, 'close-button') or contains(@id, 'close')]");
                if (Actions.IsDisplayed(adCloseButton))
                {
                    Actions.Click(adCloseButton);
                }
            }
            catch
            {
                // Ignore if ads are not present
            }
        }
    }
}
