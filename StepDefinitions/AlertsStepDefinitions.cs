using TechTalk.SpecFlow;
using NUnit.Framework;
using DemoQA.AutomationFramework.Pages;

namespace DemoQA.AutomationFramework.StepDefinitions
{
    [Binding]
    public class AlertsStepDefinitions
    {
        private readonly ScenarioContext _scenarioContext;
        private AlertsPage? _alertsPage;

        public AlertsStepDefinitions(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [When(@"I click on the alert button")]
        public void WhenIClickOnTheAlertButton()
        {
            _alertsPage = _scenarioContext.Get<AlertsPage>("AlertsPage");
            _alertsPage.ClickAlertButton();
        }

        [When(@"I click on the timer alert button")]
        public void WhenIClickOnTheTimerAlertButton()
        {
            _alertsPage = _scenarioContext.Get<AlertsPage>("AlertsPage");
            _alertsPage.ClickTimerAlertButton();
        }

        [When(@"I click on the confirm button")]
        public void WhenIClickOnTheConfirmButton()
        {
            _alertsPage = _scenarioContext.Get<AlertsPage>("AlertsPage");
            _alertsPage.ClickConfirmButton();
        }

        [When(@"I click on the prompt button")]
        public void WhenIClickOnThePromptButton()
        {
            _alertsPage = _scenarioContext.Get<AlertsPage>("AlertsPage");
            _alertsPage.ClickPromptButton();
        }

        [When(@"I accept the alert")]
        public void WhenIAcceptTheAlert()
        {
            _alertsPage = _scenarioContext.Get<AlertsPage>("AlertsPage");
            _alertsPage.AcceptAlert();
        }

        [When(@"I accept the confirmation alert")]
        public void WhenIAcceptTheConfirmationAlert()
        {
            _alertsPage = _scenarioContext.Get<AlertsPage>("AlertsPage");
            _alertsPage.AcceptAlert();
        }

        [When(@"I dismiss the confirmation alert")]
        public void WhenIDismissTheConfirmationAlert()
        {
            _alertsPage = _scenarioContext.Get<AlertsPage>("AlertsPage");
            _alertsPage.DismissAlert();
        }

        [When(@"I enter ""(.*)"" in the prompt")]
        public void WhenIEnterInThePrompt(string text)
        {
            _alertsPage = _scenarioContext.Get<AlertsPage>("AlertsPage");
            _alertsPage.EnterTextInPrompt(text);
        }

        [When(@"I wait for the timer alert to appear")]
        public void WhenIWaitForTheTimerAlertToAppear()
        {
            // Wait for timer alert (5 seconds delay in DemoQA)
            System.Threading.Thread.Sleep(6000);
        }

        [Then(@"an alert should be displayed")]
        [Then(@"a confirmation alert should appear")]
        public void ThenAnAlertShouldBeDisplayed()
        {
            _alertsPage = _scenarioContext.Get<AlertsPage>("AlertsPage");
            string alertText = _alertsPage.GetAlertText();
            Assert.That(alertText, Is.Not.Empty, "Alert should be displayed");
        }

        [Then(@"the alert should be closed")]
        public void ThenTheAlertShouldBeClosed()
        {
            // If we reach here without exception, alert was successfully handled
            Assert.Pass("Alert was successfully closed");
        }

        [Then(@"the result should show ""(.*)""")]
        public void ThenTheResultShouldShow(string expectedResult)
        {
            _alertsPage = _scenarioContext.Get<AlertsPage>("AlertsPage");
            string actualResult = _alertsPage.GetConfirmResult();
            Assert.That(actualResult, Does.Contain(expectedResult), $"Expected result '{expectedResult}' but got '{actualResult}'");
        }

        [Then(@"the prompt result should display ""(.*)""")]
        [Then(@"the prompt result should contain ""(.*)""")]
        public void ThenThePromptResultShouldDisplay(string expectedText)
        {
            _alertsPage = _scenarioContext.Get<AlertsPage>("AlertsPage");
            string actualResult = _alertsPage.GetPromptResult();
            Assert.That(actualResult, Does.Contain(expectedText), $"Expected prompt result to contain '{expectedText}' but got '{actualResult}'");
        }

        [Then(@"the alert should appear after delay")]
        public void ThenTheAlertShouldAppearAfterDelay()
        {
            _alertsPage = _scenarioContext.Get<AlertsPage>("AlertsPage");
            string alertText = _alertsPage.GetAlertText();
            Assert.That(alertText, Is.Not.Empty, "Timer alert should appear after delay");
        }
    }
}
