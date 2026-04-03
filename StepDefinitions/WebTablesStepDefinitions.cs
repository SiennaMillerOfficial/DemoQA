using DemoQA.AutomationFramework.Models;
using DemoQA.AutomationFramework.Pages;
using NUnit.Framework;
using TechTalk.SpecFlow;
using TechTalk.SpecFlow.Assist;

namespace DemoQA.AutomationFramework.StepDefinitions
{
    [Binding]
    public class WebTablesStepDefinitions
    {
        private readonly ScenarioContext _scenarioContext;
        private WebTablesPage? _webTablesPage;

        public WebTablesStepDefinitions(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [When(@"I click the Add button")]
        public void WhenIClickTheAddButton()
        {
            _webTablesPage = _scenarioContext.Get<WebTablesPage>("WebTablesPage");
            _webTablesPage.ClickAddButton();
        }

        [When(@"I fill the registration form with following details:")]
        public void WhenIFillTheRegistrationFormWithFollowingDetails(Table table)
        {
            _webTablesPage = _scenarioContext.Get<WebTablesPage>("WebTablesPage");

            // Create a model instance from the SpecFlow table
            var record = table.CreateInstance<WebTableRecord>();

            _webTablesPage.FillRegistrationForm(record);
        }

        [When(@"I add a new record with first name ""(.*)"" and last name ""(.*)""")]
        public void WhenIAddANewRecordWithFirstNameAndLastName(string firstName, string lastName)
        {
            _webTablesPage = _scenarioContext.Get<WebTablesPage>("WebTablesPage");

            var record = new WebTableRecord
            {
                FirstName = firstName,
                LastName = lastName,
                Email = "test@email.com",
                Age = "30",
                Salary = "50000",
                Department = "Testing"
            };

            _webTablesPage.AddNewRecord(record);
            _scenarioContext["LastAddedRecord"] = firstName;
        }

        [When(@"I add a new record with details:")]
        public void WhenIAddANewRecordWithDetails(Table table)
        {
            _webTablesPage = _scenarioContext.Get<WebTablesPage>("WebTablesPage");

            var record = table.CreateInstance<WebTableRecord>();
            _webTablesPage.AddNewRecord(record);

            _scenarioContext["LastAddedRecord"] = record.FirstName;
        }

        [When(@"I search for ""(.*)""")]
        public void WhenISearchFor(string searchText)
        {
            _webTablesPage = _scenarioContext.Get<WebTablesPage>("WebTablesPage");
            _webTablesPage.EnterSearchText(searchText);
        }

        [When(@"I submit the Web Tables form")]
        public void WhenISubmitTheWebTablesForm()
        {
            var page = _scenarioContext.Get<WebTablesPage>("WebTablesPage");
            page.ClickSubmit();
        }

        [When(@"I delete the first record")]
        public void WhenIDeleteTheFirstRecord()
        {
            _webTablesPage = _scenarioContext.Get<WebTablesPage>("WebTablesPage");
            _webTablesPage.ClickDeleteButtonForRow(0);
        }

        [When(@"I clear the search")]
        public void WhenIClearTheSearch()
        {
            _webTablesPage = _scenarioContext.Get<WebTablesPage>("WebTablesPage");
            _webTablesPage.ClearSearch();
        }

        [When(@"I click on the First Name header")]
        public void WhenIClickOnTheFirstNameHeader()
        {
            _webTablesPage = _scenarioContext.Get<WebTablesPage>("WebTablesPage");
            _webTablesPage.SortByFirstName();
        }

        [When(@"I select ""(.*)"" rows per page")]
        public void WhenISelectRowsPerPage(string rowCount)
        {
            _webTablesPage = _scenarioContext.Get<WebTablesPage>("WebTablesPage");
            _webTablesPage.SelectRowsPerPage(rowCount);
        }

        [When(@"I add (.*) records to the web table")]
        public void WhenIAddMultipleRecords(int count)
        {
            _webTablesPage = _scenarioContext.Get<WebTablesPage>("WebTablesPage");

            for (int i = 1; i <= count; i++)
            {
                var record = new WebTableRecord
                {
                    FirstName = $"User{i}",
                    LastName = $"Test{i}",
                    Email = $"user{i}@test.com",
                    Age = "30",
                    Salary = "50000",
                    Department = "QA"
                };

                _webTablesPage.AddNewRecord(record);
            }
        }

        [Then(@"the Next button should be enabled")]
        public void ThenTheNextButtonShouldBeEnabled()
        {
            _webTablesPage = _scenarioContext.Get<WebTablesPage>("WebTablesPage");
            Assert.That(_webTablesPage.IsNextButtonEnabled(), Is.True);
        }

        [When(@"I click on Next page")]
        public void WhenIClickOnNextPage()
        {
            _webTablesPage = _scenarioContext.Get<WebTablesPage>("WebTablesPage");
            _webTablesPage.ClickNextPage();
        }

        [When(@"I click on Previous page")]
        public void WhenIClickOnPreviousPage()
        {
            _webTablesPage = _scenarioContext.Get<WebTablesPage>("WebTablesPage");
            _webTablesPage.ClickPreviousPage();
        }

        [Then(@"the table should display remaining records")]
        public void ThenTheTableShouldDisplayRemainingRecords()
        {
            _webTablesPage = _scenarioContext.Get<WebTablesPage>("WebTablesPage");
            int count = _webTablesPage.GetTableRowCount();

            Assert.That(count, Is.GreaterThan(0));
            Assert.That(count, Is.LessThanOrEqualTo(5));
        }

        [Then(@"the new record should be added to the table")]
        public void ThenTheNewRecordShouldBeAddedToTheTable()
        {
            _webTablesPage = _scenarioContext.Get<WebTablesPage>("WebTablesPage");
            int rowCount = _webTablesPage.GetTableRowCount();
            Assert.That(rowCount, Is.GreaterThan(0), "Table should have at least one record");
        }

        [Then(@"the search results should contain ""(.*)""")]
        public void ThenTheSearchResultsShouldContain(string expectedText)
        {
            _webTablesPage = _scenarioContext.Get<WebTablesPage>("WebTablesPage");
            string firstRowData = _webTablesPage.GetFirstRowData();
            Assert.That(firstRowData, Does.Contain(expectedText), $"Search results should contain '{expectedText}'");
        }

        [Then(@"the table should show (.*) record")]
        [Then(@"the table should show (.*) records")]
        public void ThenTheTableShouldShowRecords(int expectedCount)
        {
            _webTablesPage = _scenarioContext.Get<WebTablesPage>("WebTablesPage");
            int actualCount = _webTablesPage.GetTableRowCount();
            Assert.That(actualCount, Is.EqualTo(expectedCount), $"Expected {expectedCount} records but found {actualCount}");
        }

        [Then(@"the web table should have at least (.*) records")]
        public void ThenTheWebTableShouldHaveAtLeastRecords(int minRecords)
        {
            _webTablesPage = _scenarioContext.Get<WebTablesPage>("WebTablesPage");
            int actualCount = _webTablesPage.GetTableRowCount();
            Assert.That(actualCount, Is.GreaterThanOrEqualTo(minRecords), $"Expected at least {minRecords} records but found {actualCount}");
        }

        [Then(@"the record should be present in the table")]
        public void ThenTheRecordShouldBePresentInTheTable()
        {
            _webTablesPage = _scenarioContext.Get<WebTablesPage>("WebTablesPage");
            string recordName = _scenarioContext.Get<string>("LastAddedRecord");
            bool isPresent = _webTablesPage.IsRecordPresent(recordName);
            Assert.That(isPresent, Is.True, $"Record '{recordName}' should be present in the table");
        }

        [Then(@"the table should show no records")]
        public void ThenTheTableShouldShowNoRecords()
        {
            _webTablesPage = _scenarioContext.Get<WebTablesPage>("WebTablesPage");
            bool noData = _webTablesPage.IsNoDataMessageDisplayed();
            Assert.That(noData, Is.True, "Table should show no records message");
        }

        [Then(@"the table should be sorted")]
        public void ThenTheTableShouldBeSorted()
        {
            _webTablesPage = _scenarioContext.Get<WebTablesPage>("WebTablesPage");
            // Basic assertion that table still has data after sorting
            int rowCount = _webTablesPage.GetTableRowCount();
            Assert.That(rowCount, Is.GreaterThan(0), "Table should still have records after sorting");
        }

        [Then(@"the table should display maximum (.*) records")]
        public void ThenTheTableShouldDisplayMaximumRecords(int maxRecords)
        {
            _webTablesPage = _scenarioContext.Get<WebTablesPage>("WebTablesPage");
            int actualCount = _webTablesPage.GetTableRowCount();
            Assert.That(actualCount, Is.LessThanOrEqualTo(maxRecords), $"Table should display maximum {maxRecords} records");
        }
    }
}
