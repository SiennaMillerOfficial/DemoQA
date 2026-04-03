using OpenQA.Selenium;

namespace DemoQA.AutomationFramework.Pages
{
    public class AlertsPage : BasePage
    {
        public AlertsPage(IWebDriver driver) : base(driver) { }

        // Alert buttons
        private By AlertButton => Locator.ById("alertButton");
        private By TimerAlertButton => Locator.ById("timerAlertButton");
        private By ConfirmButton => Locator.ById("confirmButton");
        private By PromptButton => Locator.ById("promtButton");

        // Result texts
        private By ConfirmResult => Locator.ById("confirmResult");
        private By PromptResult => Locator.ById("promptResult");

        #region Button Actions

        public void ClickAlertButton()
        {
            Actions.ScrollToElement(AlertButton);
            Actions.Click(AlertButton);
        }

        public void ClickTimerAlertButton()
        {
            Actions.ScrollToElement(TimerAlertButton);
            Actions.Click(TimerAlertButton);
        }

        public void ClickConfirmButton()
        {
            Actions.ScrollToElement(ConfirmButton);
            Actions.Click(ConfirmButton);
        }

        public void ClickPromptButton()
        {
            Actions.ScrollToElement(PromptButton);
            Actions.Click(PromptButton);
        }

        #endregion

        #region Alert Handling

        public string GetAlertText()
        {
            Wait.WaitForAlert();
            return Actions.GetAlertText();
        }

        public void AcceptAlert()
        {
            Wait.WaitForAlert();
            Actions.AcceptAlert();
        }

        public void DismissAlert()
        {
            Wait.WaitForAlert();
            Actions.DismissAlert();
        }

        public void EnterTextInPrompt(string text)
        {
            var alert = Wait.WaitForAlert();
            alert.SendKeys(text);
            alert.Accept();
        }

        #endregion

        #region Result Validation

        public string GetConfirmResult()
        {
            Wait.WaitForElementVisible(ConfirmResult);
            return Actions.GetText(ConfirmResult);
        }

        public string GetPromptResult()
        {
            Wait.WaitForElementVisible(PromptResult);
            return Actions.GetText(PromptResult);
        }

        #endregion

        #region High-level Workflows

        public void HandleSimpleAlert()
        {
            ClickAlertButton();
            AcceptAlert();
        }

        public void HandleTimerAlert()
        {
            ClickTimerAlertButton();
            AcceptAlert(); // Wait handled internally
        }

        public void HandleConfirmAlert(bool accept)
        {
            ClickConfirmButton();

            if (accept)
                AcceptAlert();
            else
                DismissAlert();
        }

        public void HandlePromptAlert(string text)
        {
            ClickPromptButton();
            EnterTextInPrompt(text);
        }

        #endregion
    }
}
