using TechTalk.SpecFlow;
using NUnit.Framework;
using DemoQA.AutomationFramework.Pages;

namespace DemoQA.AutomationFramework.StepDefinitions
{
    [Binding]
    public class DatePickerStepDefinitions
    {
        private readonly ScenarioContext _scenarioContext;
        private DatePickerPage? _datePickerPage;

        public DatePickerStepDefinitions(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [When(@"I select date ""(.*)"", ""(.*)"", ""(.*)""")]
        public void WhenISelectDate(string month, string year, string day)
        {
            _datePickerPage = _scenarioContext.Get<DatePickerPage>("DatePickerPage");
            _datePickerPage.SelectDate(month, year, day);
            
            _scenarioContext["SelectedMonth"] = month;
            _scenarioContext["SelectedYear"] = year;
            _scenarioContext["SelectedDay"] = day;
        }

        [Then(@"the selected date should be displayed as ""(.*)""")]
        public void ThenTheSelectedDateShouldBeDisplayedAs(string expectedDate)
        {
            _datePickerPage = _scenarioContext.Get<DatePickerPage>("DatePickerPage");
            string actualDate = _datePickerPage.GetSelectedDate();
            Assert.That(actualDate, Is.EqualTo(expectedDate), $"Expected date '{expectedDate}' but got '{actualDate}'");
        }

        [Then(@"the date picker should show the selected date")]
        public void ThenTheDatePickerShouldShowTheSelectedDate()
        {
            _datePickerPage = _scenarioContext.Get<DatePickerPage>("DatePickerPage");
            string selectedDate = _datePickerPage.GetSelectedDate();
            Assert.That(selectedDate, Is.Not.Empty, "Date picker should show a selected date");
        }

        [Then(@"the date picker should have a default date selected")]
        public void ThenTheDatePickerShouldHaveADefaultDateSelected()
        {
            _datePickerPage = _scenarioContext.Get<DatePickerPage>("DatePickerPage");
            string defaultDate = _datePickerPage.GetSelectedDate();
            Assert.That(defaultDate, Is.Not.Empty, "Date picker should have a default date selected");
        }
    }
}
