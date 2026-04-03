using DemoQA.AutomationFramework.Models;
using DemoQA.AutomationFramework.Pages;
using NUnit.Framework;
using TechTalk.SpecFlow;
using TechTalk.SpecFlow.Assist;

namespace DemoQA.AutomationFramework.StepDefinitions
{
    [Binding]
    public class TextBoxStepDefinitions
    {
        private readonly ScenarioContext _scenarioContext;
        private TextBoxPage? _textBoxPage;

        public TextBoxStepDefinitions(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [When(@"I enter full name ""(.*)""")]
        public void WhenIEnterFullName(string fullName)
        {
            _textBoxPage = _scenarioContext.Get<TextBoxPage>("TextBoxPage");
            _textBoxPage.EnterFullName(fullName);
        }

        [When(@"I enter email ""(.*)""")]
        public void WhenIEnterEmail(string email)
        {
            _textBoxPage = _scenarioContext.Get<TextBoxPage>("TextBoxPage");
            _textBoxPage.EnterEmail(email);
        }

        [When(@"I enter current address ""(.*)""")]
        public void WhenIEnterCurrentAddress(string address)
        {
            _textBoxPage = _scenarioContext.Get<TextBoxPage>("TextBoxPage");
            _textBoxPage.EnterCurrentAddress(address);
        }

        [When(@"I enter permanent address ""(.*)""")]
        public void WhenIEnterPermanentAddress(string address)
        {
            _textBoxPage = _scenarioContext.Get<TextBoxPage>("TextBoxPage");
            _textBoxPage.EnterPermanentAddress(address);
        }

        [When(@"I click the submit button")]
        [When(@"I submit the form")]
        public void WhenIClickTheSubmitButton()
        {
            _textBoxPage = _scenarioContext.Get<TextBoxPage>("TextBoxPage");
            _textBoxPage.ClickSubmit();
        }

        [When(@"I fill the text box form with following data:")]
        public void WhenIFillTheTextBoxFormWithFollowingData(Table table)
        {
            _textBoxPage = _scenarioContext.Get<TextBoxPage>("TextBoxPage");

            var formData = table.CreateInstance<TextBoxFormData>();

            _textBoxPage.FillForm(
                formData.FullName,
                formData.Email,
                formData.CurrentAddress,
                formData.PermanentAddress
            );
        }

        [Then(@"the output should be displayed")]
        public void ThenTheOutputShouldBeDisplayed()
        {
            _textBoxPage = _scenarioContext.Get<TextBoxPage>("TextBoxPage");
            Assert.That(_textBoxPage.IsOutputDisplayed(), Is.True, "Output should be displayed after form submission");
        }

        [Then(@"the output should contain name ""(.*)""")]
        public void ThenTheOutputShouldContainName(string expectedName)
        {
            _textBoxPage = _scenarioContext.Get<TextBoxPage>("TextBoxPage");
            string actualName = _textBoxPage.GetOutputName();
            Assert.That(actualName, Does.Contain(expectedName), $"Expected name '{expectedName}' not found in output");
        }

        [Then(@"the output should contain email ""(.*)""")]
        public void ThenTheOutputShouldContainEmail(string expectedEmail)
        {
            _textBoxPage = _scenarioContext.Get<TextBoxPage>("TextBoxPage");
            string actualEmail = _textBoxPage.GetOutputEmail();
            Assert.That(actualEmail, Does.Contain(expectedEmail), $"Expected email '{expectedEmail}' not found in output");
        }

        [Then(@"the submitted data should be displayed correctly")]
        public void ThenTheSubmittedDataShouldBeDisplayedCorrectly()
        {
            _textBoxPage = _scenarioContext.Get<TextBoxPage>("TextBoxPage");
            Assert.That(_textBoxPage.IsOutputDisplayed(), Is.True, "Submitted data should be displayed");
        }
    }
}
