using TechTalk.SpecFlow;
using NUnit.Framework;
using DemoQA.AutomationFramework.Pages;

namespace DemoQA.AutomationFramework.StepDefinitions
{
    [Binding]
    public class FileUploadDownloadStepDefinitions
    {
        private readonly ScenarioContext _scenarioContext;
        private UploadDownloadPage? _uploadDownloadPage;
        private string _testFilePath = string.Empty;

        public FileUploadDownloadStepDefinitions(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [Given(@"I have a test file ""(.*)""")]
        public void GivenIHaveATestFile(string fileName)
        {
            // Create a test file in temp directory
            string tempPath = Path.GetTempPath();
            _testFilePath = Path.Combine(tempPath, fileName);

            // Create the test file with some content
            File.WriteAllText(_testFilePath, $"This is a test file: {fileName}\nCreated for automation testing.");
            
            _scenarioContext["TestFilePath"] = _testFilePath;
            _scenarioContext["TestFileName"] = fileName;
        }

        [When(@"I upload the file")]
        public void WhenIUploadTheFile()
        {
            _uploadDownloadPage = _scenarioContext.Get<UploadDownloadPage>("UploadDownloadPage");
            _testFilePath = _scenarioContext.Get<string>("TestFilePath");
            _uploadDownloadPage.UploadFile(_testFilePath);
        }

        [When(@"I click the download button")]
        public void WhenIClickTheDownloadButton()
        {
            _uploadDownloadPage = _scenarioContext.Get<UploadDownloadPage>("UploadDownloadPage");
            _uploadDownloadPage.ClickDownloadButton();
        }

        [Then(@"the uploaded file path should display ""(.*)""")]
        [Then(@"the uploaded file path should contain ""(.*)""")]
        public void ThenTheUploadedFilePathShouldDisplay(string fileName)
        {
            _uploadDownloadPage = _scenarioContext.Get<UploadDownloadPage>("UploadDownloadPage");
            bool isUploaded = _uploadDownloadPage.IsFileUploaded(fileName);
            Assert.That(isUploaded, Is.True, $"File '{fileName}' should be uploaded successfully");
        }

        [Then(@"the file should be uploaded successfully")]
        public void ThenTheFileShouldBeUploadedSuccessfully()
        {
            _uploadDownloadPage = _scenarioContext.Get<UploadDownloadPage>("UploadDownloadPage");
            string uploadedPath = _uploadDownloadPage.GetUploadedFilePath();
            Assert.That(uploadedPath, Is.Not.Empty, "File should be uploaded successfully");
        }

        [Then(@"the uploaded file name should be displayed")]
        public void ThenTheUploadedFileNameShouldBeDisplayed()
        {
            _uploadDownloadPage = _scenarioContext.Get<UploadDownloadPage>("UploadDownloadPage");
            string fileName = _scenarioContext.Get<string>("TestFileName");
            bool isDisplayed = _uploadDownloadPage.IsFileUploaded(fileName);
            Assert.That(isDisplayed, Is.True, "Uploaded file name should be displayed");
        }

        [Then(@"the file should be downloaded")]
        [Then(@"a file should be downloaded successfully")]
        public void ThenTheFileShouldBeDownloaded()
        {
            _uploadDownloadPage = _scenarioContext.Get<UploadDownloadPage>("UploadDownloadPage");
            // Check for default downloaded file name from DemoQA
            bool isDownloaded = _uploadDownloadPage.IsFileDownloaded("sampleFile.jpeg", 10);
            Assert.That(isDownloaded, Is.True, "File should be downloaded successfully");
        }

        [Then(@"the downloaded file should exist in downloads folder")]
        public void ThenTheDownloadedFileShouldExistInDownloadsFolder()
        {
            _uploadDownloadPage = _scenarioContext.Get<UploadDownloadPage>("UploadDownloadPage");
            string downloadPath = _uploadDownloadPage.GetDownloadedFilePath();
            Assert.That(Directory.Exists(downloadPath), Is.True, "Downloads folder should exist");
        }

        [AfterScenario]
        public void CleanupTestFiles()
        {
            // Clean up test files
            if (_scenarioContext.ContainsKey("TestFilePath"))
            {
                string filePath = _scenarioContext.Get<string>("TestFilePath");
                if (File.Exists(filePath))
                {
                    try
                    {
                        File.Delete(filePath);
                    }
                    catch
                    {
                        // Ignore cleanup errors
                    }
                }
            }
        }
    }
}
