using OpenQA.Selenium;
using DemoQA.AutomationFramework.Pages;

namespace DemoQA.AutomationFramework.Components
{
    public class LeftMenuComponent : BasePage
    {
        public LeftMenuComponent(IWebDriver driver) : base(driver)
        {
        }

        #region Navigation Methods (Using Generic Method)

        public void NavigateToTextBox()
        {
            NavigateToMenuItem("Text Box", "text-box");
        }

        public void NavigateToWebTables()
        {
            NavigateToMenuItem("Web Tables", "webtables");
        }

        public void NavigateToUploadDownload()
        {
            NavigateToMenuItem("Upload and Download", "upload-download");
        }

        public void NavigateToPracticeForm()
        {
            NavigateToMenuItem("Practice Form", "automation-practice-form");
        }

        public void NavigateToAlerts()
        {
            NavigateToMenuItem("Alerts", "alerts");
        }

        public void NavigateToDatePicker()
        {
            NavigateToMenuItem("Date Picker", "date-picker");
        }

        #endregion

        #region Generic Navigation (Single Source of Truth)

        public void NavigateToMenuItem(string menuItemName, string expectedUrlPart)
        {
            var menuItem =
                Locator.ByXPath($"//span[normalize-space()='{menuItemName}']");

            NavigateAndWait(menuItem, expectedUrlPart);
        }

        private void NavigateAndWait(By menuItem, string expectedUrlPart)
        {
            Wait.WaitForElementClickable(menuItem);
            Actions.ScrollToElement(menuItem);
            Actions.Click(menuItem);
            Wait.WaitForUrlContains(expectedUrlPart);
        }

        #endregion
    }
}
