using OpenQA.Selenium;

namespace DemoQA.AutomationFramework.Pages
{
    public class TextBoxPage : BasePage
    {
        // Form fields
        private By FullNameInput => Locator.ById("userName");
        private By EmailInput => Locator.ById("userEmail");
        private By CurrentAddressInput => Locator.ById("currentAddress");
        private By PermanentAddressInput => Locator.ById("permanentAddress");
        private By SubmitButton => Locator.ById("submit");

        // Output fields
        private By OutputName => Locator.ById("name");
        private By OutputEmail => Locator.ById("email");
        private By OutputBox => Locator.ById("output");

        public TextBoxPage(IWebDriver driver) : base(driver) { }

        public void EnterFullName(string fullName) =>
            Actions.EnterText(FullNameInput, fullName);

        public void EnterEmail(string email) =>
            Actions.EnterText(EmailInput, email);

        public void EnterCurrentAddress(string address) =>
            Actions.EnterText(CurrentAddressInput, address);

        public void EnterPermanentAddress(string address) =>
            Actions.EnterText(PermanentAddressInput, address);

        public void ClickSubmit()
        {
            By submitButton = Locator.ByButtonText("Submit");
            Actions.ScrollToElement(submitButton);
            Actions.Click(submitButton);
        }

        public bool IsOutputDisplayed() =>
            Actions.IsDisplayed(OutputBox);

        public string GetOutputName() =>
            Actions.GetText(OutputName);

        public string GetOutputEmail() =>
            Actions.GetText(OutputEmail);

        public void FillForm(string fullName, string email, string currentAddress, string permanentAddress)
        {
            EnterFullName(fullName);
            EnterEmail(email);
            EnterCurrentAddress(currentAddress);
            EnterPermanentAddress(permanentAddress);
            ClickSubmit();
        }
    }
}
