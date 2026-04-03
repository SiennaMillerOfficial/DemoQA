using OpenQA.Selenium;
using System;
using System.IO;

namespace DemoQA.AutomationFramework.Pages
{
    public class UploadDownloadPage : BasePage
    {
        private By DownloadButton => Locator.ById("downloadButton");
        private By UploadFileInput => Locator.ById("uploadFile");
        private By UploadedFilePath => Locator.ById("uploadedFilePath");

        public UploadDownloadPage(IWebDriver driver) : base(driver) { }

        public void ClickDownloadButton()
        {
            Actions.ScrollToElement(DownloadButton);
            Actions.Click(DownloadButton);
        }

        public void UploadFile(string filePath)
        {
            Actions.UploadFile(UploadFileInput, filePath);
        }

        public string GetUploadedFilePath()
        {
            Wait.WaitForElementVisible(UploadedFilePath);
            return Actions.GetText(UploadedFilePath);
        }

        public bool IsFileUploaded(string fileName)
        {
            string uploadedPath = GetUploadedFilePath();
            return uploadedPath.Contains(fileName);
        }

        public string GetDownloadedFilePath()
        {
            // Default Downloads directory
            string downloadPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            return downloadPath;
        }

        public bool IsFileDownloaded(string fileName, int timeoutSeconds = 10)
        {
            string downloadPath = GetDownloadedFilePath();
            string filePath = Path.Combine(downloadPath, fileName);

            // Wait for file to be downloaded
            for (int i = 0; i < timeoutSeconds; i++)
            {
                if (File.Exists(filePath))
                    return true;

                System.Threading.Thread.Sleep(1000);
            }

            return false;
        }
    }
}
