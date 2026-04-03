using DemoQA.AutomationFramework.Models;
using OpenQA.Selenium;
using System.Collections.Generic;

namespace DemoQA.AutomationFramework.Pages
{
    public class PracticeFormPage : BasePage
    {
        // Form fields
        private By FirstNameInput => Locator.ById("firstName");
        private By LastNameInput => Locator.ById("lastName");
        private By EmailInput => Locator.ById("userEmail");
        private By MobileInput => Locator.ById("userNumber");
        private By SubjectsInput => Locator.ById("subjectsInput");
        private By CurrentAddressInput => Locator.ById("currentAddress");

        // Gender radios
        private By MaleGenderRadio => Locator.ByLabel("Male");
        private By FemaleGenderRadio => Locator.ByLabel("Female");
        private By OtherGenderRadio => Locator.ByLabel("Other");

        // Hobbies
        private By SportsHobby => Locator.ByLabel("Sports");
        private By ReadingHobby => Locator.ByLabel("Reading");
        private By MusicHobby => Locator.ByLabel("Music");

        // Date picker
        private By DateOfBirthInput => Locator.ById("dateOfBirthInput");
        private By MonthDropdown => Locator.ByCss(".react-datepicker__month-select");
        private By YearDropdown => Locator.ByCss(".react-datepicker__year-select");

        // State & City
        private By StateDropdown => Locator.ById("state");
        private By CityDropdown => Locator.ById("city");

        // Confirmation modal
        private By ConfirmationModal => Locator.ByCss(".modal-content");
        private By ConfirmationMessage => Locator.ById("example-modal-sizes-title-lg");
        private By CloseModalButton => Locator.ById("closeLargeModal");

        public PracticeFormPage(IWebDriver driver) : base(driver) { }

        #region Form Actions

        public void EnterFirstName(string firstName) =>
            Actions.EnterText(FirstNameInput, firstName);

        public void EnterLastName(string lastName) =>
            Actions.EnterText(LastNameInput, lastName);

        public void EnterEmail(string email) =>
            Actions.EnterText(EmailInput, email);

        public void EnterMobile(string mobile) =>
            Actions.EnterText(MobileInput, mobile);

        public void SelectGender(string gender)
        {
            By genderLocator = gender.ToLower() switch
            {
                "male" => MaleGenderRadio,
                "female" => FemaleGenderRadio,
                "other" => OtherGenderRadio,
                _ => throw new ArgumentException("Invalid gender value")
            };

            Actions.ScrollToElement(genderLocator);
            Actions.Click(genderLocator);
        }

        public void SelectDateOfBirth(string month, string year, string day)
        {
            Actions.Click(DateOfBirthInput);
            Wait.WaitForElementVisible(MonthDropdown);
            Actions.SelectByText(MonthDropdown, month);
            Actions.SelectByText(YearDropdown, year);

            By dayLocator = Locator.ByXPath(
                $"//div[contains(@class,'react-datepicker__day') " +
                $"and normalize-space(text())='{day}' " +
                $"and not(contains(@class,'outside-month'))]"
            );
            Actions.Click(dayLocator);
        }

        public void EnterSubjects(string subject)
        {
            Actions.EnterText(SubjectsInput, subject);
            Actions.EnterText(SubjectsInput, Keys.Enter);
        }

        public void SelectHobbies(params string[] hobbies)
        {
            foreach (var hobby in hobbies)
            {
                By hobbyLocator = hobby.ToLower() switch
                {
                    "sports" => SportsHobby,
                    "reading" => ReadingHobby,
                    "music" => MusicHobby,
                    _ => null
                };

                if (hobbyLocator == null) continue;

                Actions.ScrollToElement(hobbyLocator);
                Actions.Click(hobbyLocator);
            }
        }

        public void EnterCurrentAddress(string address) =>
            Actions.EnterText(CurrentAddressInput, address);

        public void SelectState(string state)
        {
            Actions.ScrollToElement(StateDropdown);
            Actions.Click(StateDropdown);

            By stateOption = Locator.ByText(state);
            Wait.WaitForElementVisible(stateOption);
            Actions.Click(stateOption);
        }

        public void SelectCity(string city)
        {
            Actions.ScrollToElement(CityDropdown);
            Actions.Click(CityDropdown);

            By cityOption = Locator.ByText(city);
            Wait.WaitForElementVisible(cityOption);
            Actions.Click(cityOption);
        }

        public void ClickSubmit()
        {
            By submitButton = Locator.ByButtonText("Submit");
            Actions.ScrollToElement(submitButton);
            Actions.Click(submitButton);
        }

        /// <summary>
        /// Fill the form using a Student model object
        /// </summary>
        public void FillForm(Student student)
        {
            Actions.EnterText(FirstNameInput, student.FirstName);
            Actions.EnterText(LastNameInput, student.LastName);
            if (!string.IsNullOrEmpty(student.Email))
            {
                Actions.EnterText(EmailInput, student.Email);
            }
            SelectGender(student.Gender);
            Actions.EnterText(MobileInput, student.Mobile);

            if (!string.IsNullOrEmpty(student.Hobbies))
                SelectHobbies(student.Hobbies.Split(','));

            if (!string.IsNullOrEmpty(student.Subjects))
                EnterSubjects(student.Subjects);

            if (!string.IsNullOrEmpty(student.CurrentAddress))
                EnterCurrentAddress(student.CurrentAddress);

            if (!string.IsNullOrEmpty(student.State))
                SelectState(student.State);

            if (!string.IsNullOrEmpty(student.City))
                SelectCity(student.City);

            if (!string.IsNullOrEmpty(student.DateOfBirth))
            {
                var dobParts = student.DateOfBirth.Split(',');
                if (dobParts.Length == 3)
                    SelectDateOfBirth(dobParts[0], dobParts[1], dobParts[2]);
            }
        }

        #endregion

        #region Confirmation Modal Actions

        public bool IsConfirmationModalDisplayed()
        {
            try
            {
                Wait.WaitForElementVisible(ConfirmationModal);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public string GetConfirmationMessage() =>
            Actions.GetText(ConfirmationMessage);

        public void CloseConfirmationModal() =>
            Actions.Click(CloseModalButton);

        public Dictionary<string, string> GetConfirmationData()
        {
            var data = new Dictionary<string, string>();

            var rows = Actions.GetElements(
                Locator.ByXPath("//table[contains(@class,'table')]//tr")
            );

            foreach (var row in rows)
            {
                var cells = row.FindElements(By.TagName("td"));
                if (cells.Count == 2)
                {
                    data[cells[0].Text] = cells[1].Text;
                }
            }

            return data;
        }

        #endregion
    }
}
