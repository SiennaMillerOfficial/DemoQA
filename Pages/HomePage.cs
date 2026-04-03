using OpenQA.Selenium;
using DemoQA.AutomationFramework.Configuration;

namespace DemoQA.AutomationFramework.Pages
{
    public class HomePage : BasePage
    {
        private readonly string _baseUrl;

        public HomePage(IWebDriver driver) : base(driver)
        {
            _baseUrl = ConfigurationManager.Instance.GetBaseUrl();
        }

        #region Navigation Locators (using utility)

        private By ElementsCard => Locator.ByText("Elements");
        private By FormsCard => Locator.ByText("Forms");
        private By AlertsFrameWindowsCard => Locator.ByText("Alerts, Frame & Windows");
        private By WidgetsCard => Locator.ByText("Widgets");

        #endregion

        /// <summary>
        /// Navigate to base URL and close ads if present
        /// </summary>
        public void Open()
        {
            NavigateTo(_baseUrl);
            CloseAdsIfPresent();
        }

        #region Navigation Actions

        public void ClickElementsCard()
        {
            Actions.ScrollToElement(ElementsCard);
            Actions.Click(ElementsCard);
        }

        public void ClickFormsCard()
        {
            Actions.ScrollToElement(FormsCard);
            Actions.Click(FormsCard);
        }

        public void ClickAlertsFrameWindowsCard()
        {
            Actions.ScrollToElement(AlertsFrameWindowsCard);
            Actions.Click(AlertsFrameWindowsCard);
        }

        public void ClickWidgetsCard()
        {
            Actions.ScrollToElement(WidgetsCard);
            Actions.Click(WidgetsCard);
        }

        #endregion
    }
}
