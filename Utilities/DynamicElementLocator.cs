using OpenQA.Selenium;
using System.Collections.Generic;

namespace DemoQA.AutomationFramework.Utilities
{
    /// <summary>
    /// Dynamic element locator that finds elements at runtime based on various strategies
    /// Also provides By helpers for Actions helper methods
    /// </summary>
    public class DynamicElementLocator
    {
        private readonly IWebDriver _driver;

        public DynamicElementLocator(IWebDriver driver)
        {
            _driver = driver;
        }

        #region By Helpers for Actions

        public By ById(string id) => By.Id(id);

        public By ByCss(string css) => By.CssSelector(css);

        public By ByXPath(string xpath) => By.XPath(xpath);

        public By ByLabel(string labelText) => By.XPath($"//label[normalize-space(text())='{labelText}']");

        public By ByText(string text) => By.XPath($"//*[normalize-space(text())='{text}']");

        public By ByButtonText(string text) => By.XPath(
            $"//button[normalize-space(text())='{text}'] | " +
            $"//input[@type='button' and @value='{text}'] | " +
            $"//input[@type='submit' and @value='{text}']"
        );

        #endregion
    }
}
