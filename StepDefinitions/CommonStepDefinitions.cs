using TechTalk.SpecFlow;
using NUnit.Framework;
using DemoQA.AutomationFramework.Pages;
using DemoQA.AutomationFramework.Components;
using DemoQA.AutomationFramework.Drivers;

namespace DemoQA.AutomationFramework.StepDefinitions
{
    [Binding]
    public class CommonStepDefinitions
    {
        private readonly ScenarioContext _scenarioContext;
        private HomePage? _homePage;
        private LeftMenuComponent? _leftMenu;

        public CommonStepDefinitions(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [Given(@"I am on the DemoQA home page")]
        public void GivenIAmOnTheDemoQAHomePage()
        {
            _homePage = new HomePage(DriverManager.Driver);
            _homePage.Open();
            _scenarioContext["HomePage"] = _homePage;
        }

        [Given(@"I navigate to the Elements section")]
        [When(@"I navigate to the Elements section")]
        public void WhenINavigateToTheElementsSection()
        {
            _homePage = _scenarioContext.Get<HomePage>("HomePage");
            _homePage.ClickElementsCard();
            _leftMenu = new LeftMenuComponent(DriverManager.Driver);
            _scenarioContext["LeftMenu"] = _leftMenu;
        }

        [Given(@"I navigate to the Forms section")]
        [When(@"I navigate to the Forms section")]
        public void WhenINavigateToTheFormsSection()
        {
            _homePage = _scenarioContext.Get<HomePage>("HomePage");
            _homePage.ClickFormsCard();
            _leftMenu = new LeftMenuComponent(DriverManager.Driver);
            _scenarioContext["LeftMenu"] = _leftMenu;
        }

        [Given(@"I navigate to the Widgets section")]
        [When(@"I navigate to the Widgets section")]
        public void WhenINavigateToTheWidgetsSection()
        {
            _homePage = _scenarioContext.Get<HomePage>("HomePage");
            _homePage.ClickWidgetsCard();
            _leftMenu = new LeftMenuComponent(DriverManager.Driver);
            _scenarioContext["LeftMenu"] = _leftMenu;
        }

        [Given(@"I navigate to the Alerts Frame Windows section")]
        [When(@"I navigate to the Alerts Frame Windows section")]
        public void WhenINavigateToTheAlertsFrameWindowsSection()
        {
            _homePage = _scenarioContext.Get<HomePage>("HomePage");
            _homePage.ClickAlertsFrameWindowsCard();
            _leftMenu = new LeftMenuComponent(DriverManager.Driver);
            _scenarioContext["LeftMenu"] = _leftMenu;
        }

        [Given(@"I navigate to Text Box page")]
        [When(@"I navigate to Text Box page")]
        public void WhenINavigateToTextBoxPage()
        {
            _leftMenu = _scenarioContext.Get<LeftMenuComponent>("LeftMenu");
            _leftMenu.NavigateToTextBox();
            
            var textBoxPage = new TextBoxPage(DriverManager.Driver);
            _scenarioContext["TextBoxPage"] = textBoxPage;
        }

        [Given(@"I navigate to Web Tables page")]
        [When(@"I navigate to Web Tables page")]
        public void WhenINavigateToWebTablesPage()
        {
            _leftMenu = _scenarioContext.Get<LeftMenuComponent>("LeftMenu");
            _leftMenu.NavigateToWebTables();
            
            var webTablesPage = new WebTablesPage(DriverManager.Driver);
            _scenarioContext["WebTablesPage"] = webTablesPage;
        }

        [Given(@"I navigate to Date Picker page")]
        [When(@"I navigate to Date Picker page")]
        public void WhenINavigateToDatePickerPage()
        {
            _leftMenu = _scenarioContext.Get<LeftMenuComponent>("LeftMenu");
            _leftMenu.NavigateToDatePicker();
            
            var datePickerPage = new DatePickerPage(DriverManager.Driver);
            _scenarioContext["DatePickerPage"] = datePickerPage;
        }

        [Given(@"I navigate to Alerts page")]
        [When(@"I navigate to Alerts page")]
        public void WhenINavigateToAlertsPage()
        {
            _leftMenu = _scenarioContext.Get<LeftMenuComponent>("LeftMenu");
            _leftMenu.NavigateToAlerts();
            
            var alertsPage = new AlertsPage(DriverManager.Driver);
            _scenarioContext["AlertsPage"] = alertsPage;
        }

        [Given(@"I navigate to Upload and Download page")]
        [When(@"I navigate to Upload and Download page")]
        public void WhenINavigateToUploadAndDownloadPage()
        {
            _leftMenu = _scenarioContext.Get<LeftMenuComponent>("LeftMenu");
            _leftMenu.NavigateToUploadDownload();
            
            var uploadDownloadPage = new UploadDownloadPage(DriverManager.Driver);
            _scenarioContext["UploadDownloadPage"] = uploadDownloadPage;
        }

        [Given(@"I navigate to Practice Form page")]
        [When(@"I navigate to Practice Form page")]
        public void WhenINavigateToPracticeFormPage()
        {
            _leftMenu = _scenarioContext.Get<LeftMenuComponent>("LeftMenu");
            _leftMenu.NavigateToPracticeForm();
            
            var practiceFormPage = new PracticeFormPage(DriverManager.Driver);
            _scenarioContext["PracticeFormPage"] = practiceFormPage;
        }
    }
}
