using DemoQA.AutomationFramework.Models;
using DemoQA.AutomationFramework.Pages;
using NUnit.Framework;
using TechTalk.SpecFlow;
using TechTalk.SpecFlow.Assist;

namespace DemoQA.AutomationFramework.StepDefinitions
{
    [Binding]
    public class PracticeFormStepDefinitions
    {
        private readonly ScenarioContext _scenarioContext;
        private PracticeFormPage? _practiceFormPage;

        public PracticeFormStepDefinitions(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [When(@"I fill the registration form with:")]
        async public void WhenIFillTheRegistrationFormWith(Table table)
        {
            _practiceFormPage = _scenarioContext.Get<PracticeFormPage>("PracticeFormPage");
            var student = table.CreateInstance<Student>();
            _practiceFormPage.FillForm(student);
            _scenarioContext["CurrentStudent"] = student;
        }

        [When(@"I submit the registration form")]
        public void WhenISubmitTheRegistrationForm()
        {
            _practiceFormPage = _scenarioContext.Get<PracticeFormPage>("PracticeFormPage");
            _practiceFormPage.ClickSubmit();
        }

        [When(@"I submit the registration form without filling required fields")]
        public void WhenISubmitTheRegistrationFormWithoutFillingRequiredFields()
        {
            _practiceFormPage = _scenarioContext.Get<PracticeFormPage>("PracticeFormPage");
            _practiceFormPage.ClickSubmit();
        }

        [Then(@"the confirmation modal should be displayed")]
        public void ThenTheConfirmationModalShouldBeDisplayed()
        {
            _practiceFormPage = _scenarioContext.Get<PracticeFormPage>("PracticeFormPage");
            bool isDisplayed = _practiceFormPage.IsConfirmationModalDisplayed();
            Assert.That(isDisplayed, Is.True, "Confirmation modal should be displayed after form submission");
        }

        [Then(@"the modal should show ""(.*)""")]
        public void ThenTheModalShouldShow(string expectedMessage)
        {
            _practiceFormPage = _scenarioContext.Get<PracticeFormPage>("PracticeFormPage");
            string actualMessage = _practiceFormPage.GetConfirmationMessage();
            Assert.That(actualMessage, Does.Contain(expectedMessage), $"Expected message '{expectedMessage}' not found in modal");
        }

        [Then(@"the form should be submitted successfully")]
        public void ThenTheFormShouldBeSubmittedSuccessfully()
        {
            _practiceFormPage = _scenarioContext.Get<PracticeFormPage>("PracticeFormPage");
            bool isDisplayed = _practiceFormPage.IsConfirmationModalDisplayed();
            Assert.That(isDisplayed, Is.True, "Form should be submitted successfully");
        }

        [Then(@"the form should not be submitted")]
        public void ThenTheFormShouldNotBeSubmitted()
        {
            _practiceFormPage = _scenarioContext.Get<PracticeFormPage>("PracticeFormPage");
            bool isDisplayed = _practiceFormPage.IsConfirmationModalDisplayed();
            Assert.That(isDisplayed, Is.False, "Form should not be submitted when required fields are empty");
        }

        [Then(@"the confirmation should display the student name ""(.*)""")]
        public void ThenTheConfirmationShouldDisplayTheStudentName(string expectedFullName)
        {
            _practiceFormPage = _scenarioContext.Get<PracticeFormPage>("PracticeFormPage");
            string actualName = _practiceFormPage.GetConfirmationData()["Student Name"];

            Assert.That(actualName, Is.EqualTo(expectedFullName));
        }

        [AfterScenario("@forms")]
        public void CloseModalIfOpen()
        {
            try
            {
                if (_practiceFormPage != null && _practiceFormPage.IsConfirmationModalDisplayed())
                {
                    _practiceFormPage.CloseConfirmationModal();
                }
            }
            catch
            {
                // Ignore if modal is not present
            }
        }
    }
}
