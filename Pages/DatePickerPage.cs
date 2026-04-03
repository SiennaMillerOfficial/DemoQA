using OpenQA.Selenium;

namespace DemoQA.AutomationFramework.Pages
{
    public class DatePickerPage : BasePage
    {
        public DatePickerPage(IWebDriver driver) : base(driver) { }

        // Inputs
        private By DatePickerInput => Locator.ById("datePickerMonthYearInput");

        // Dropdowns and navigation
        private By MonthDropdown => Locator.ByCss(".react-datepicker__month-select");
        private By YearDropdown => Locator.ByCss(".react-datepicker__year-select");

        // Day locator is dynamic, built at runtime
        private By Day(string day) =>
            Locator.ByXPath($"//div[contains(@class, 'react-datepicker__day') and text()='{day}' and not(contains(@class, 'outside-month'))]");


        #region Date Picker Actions

        public void ClickDatePicker()
        {
            Actions.ScrollToElement(DatePickerInput);
            Actions.Click(DatePickerInput);
        }


        public void SelectMonth(string month)
        {
            Wait.WaitForElementVisible(MonthDropdown);
            Actions.ScrollToElement(MonthDropdown);
            Actions.SelectByText(MonthDropdown, month);
        }

        public void SelectYear(string year)
        {
            Wait.WaitForElementVisible(YearDropdown);
            Actions.ScrollToElement(YearDropdown);
            Actions.SelectByText(YearDropdown, year);
        }

        public void SelectDay(string day)
        {
            Wait.WaitForElementClickable(Day(day));
            Actions.ScrollToElement(Day(day));
            Actions.Click(Day(day));
        }

        #endregion

        #region Combined Methods

        public void SelectDate(string month, string year, string day)
        {
            ClickDatePicker();
            SelectMonth(month);
            SelectYear(year);
            SelectDay(day);
        }

        #endregion

        #region Get Selected Values

        public string GetSelectedDate()
        {
            return Actions.GetAttribute(DatePickerInput, "value");
        }

        #endregion
    }
}
