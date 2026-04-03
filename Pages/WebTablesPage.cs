using DemoQA.AutomationFramework.Models;
using OpenQA.Selenium;

namespace DemoQA.AutomationFramework.Pages
{
    public class WebTablesPage : BasePage
    {
        // Buttons & inputs
        private By AddButton => Locator.ById("addNewRecordButton");
        private By SearchBox => Locator.ById("searchBox");

        // Modal form inputs
        private By FirstNameInput => Locator.ById("firstName");
        private By LastNameInput => Locator.ById("lastName");
        private By EmailInput => Locator.ById("userEmail");
        private By AgeInput => Locator.ById("age");
        private By SalaryInput => Locator.ById("salary");
        private By DepartmentInput => Locator.ById("department");
        private By SubmitButton => Locator.ById("submit");

        // Table elements
        private By TableRows => Locator.ByXPath("//div[@class='rt-tbody']//div[@role='row' and contains(@class,'-odd') or contains(@class,'-even')]");
        private By EditButtons => Locator.ByXPath("//span[@title='Edit']");
        private By DeleteButtons => Locator.ByXPath("//span[@title='Delete']");

        // Table headers
        private By FirstNameHeader => Locator.ByText("First Name");

        // Pagination
        private By NextPageButton => Locator.ByText("Next");
        private By PreviousPageButton => Locator.ByText("Previous");
        private By RowsPerPageSelect => Locator.ByXPath("//select[@aria-label='rows per page']");

        // No data message
        private By NoRowsMessage => Locator.ByText("No rows found");

        public WebTablesPage(IWebDriver driver) : base(driver) { }

        // Actions
        public void ClickAddButton() => Actions.Click(AddButton);

        public void EnterSearchText(string searchText) => Actions.EnterText(SearchBox, searchText);

        public void ClickSubmit() => Actions.Click(SubmitButton);

        public void FillRegistrationForm(WebTableRecord record)
        {
            Actions.EnterText(Locator.ById("firstName"), record.FirstName);
            Actions.EnterText(Locator.ById("lastName"), record.LastName);
            Actions.EnterText(Locator.ById("userEmail"), record.Email);
            Actions.EnterText(Locator.ById("age"), record.Age);
            Actions.EnterText(Locator.ById("salary"), record.Salary);
            Actions.EnterText(Locator.ById("department"), record.Department);
        }

        public void AddNewRecord(WebTableRecord record)
        {
            ClickAddButton();
            Wait.WaitForElementVisible(Locator.ById("firstName"));
            FillRegistrationForm(record);
            ClickSubmit();
        }

        public int GetTableRowCount()
        {
            try
            {
                var rows = Actions.GetElements(TableRows);
                return rows.Count(row => !string.IsNullOrWhiteSpace(row.Text));
            }
            catch
            {
                return 0;
            }
        }

        public bool IsRecordPresent(string searchText)
        {
            EnterSearchText(searchText);
            System.Threading.Thread.Sleep(500); // wait for filtering

            if (Actions.IsDisplayed(NoRowsMessage))
                return false;

            return GetTableRowCount() > 0;
        }

        public void ClickEditButtonForRow(int rowIndex)
        {
            var editButtons = Actions.GetElements(EditButtons);
            if (editButtons.Count > rowIndex)
                editButtons.ElementAt(rowIndex).Click();
        }

        public void ClickDeleteButtonForRow(int rowIndex)
        {
            var deleteButtons = Actions.GetElements(DeleteButtons);
            if (deleteButtons.Count > rowIndex)
                deleteButtons.ElementAt(rowIndex).Click();
        }

        // Pagination

        public void SelectRowsPerPage(string value) => Actions.SelectByValue(RowsPerPageSelect, value);

        public bool IsNextButtonEnabled() => Actions.IsEnabled(NextPageButton);

        public void ClickNextPage()
        {
            Actions.ScrollToElement(NextPageButton);
            Actions.Click(NextPageButton);
        }

        public void ClickPreviousPage()
        {
            Actions.ScrollToElement(PreviousPageButton);
            Actions.Click(PreviousPageButton);
        }

        // Sorting
        public void SortByFirstName() => Actions.Click(FirstNameHeader);

        public string GetFirstRowData()
        {
            var rows = Actions.GetElements(TableRows);
            if (rows.Count > 0)
                return rows.First().Text;

            return string.Empty;
        }

        public bool IsNoDataMessageDisplayed() => Actions.IsDisplayed(NoRowsMessage);

        public void ClearSearch() => Actions.ClearField(SearchBox);
    }
}
