using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace DemoQA.AutomationFramework.Utilities
{
    public class ElementActions
    {
        private readonly IWebDriver _driver;
        private readonly WaitHelper _waitHelper;
        private readonly Actions _actions;

        public ElementActions(IWebDriver driver)
        {
            _driver = driver;
            _waitHelper = new WaitHelper(driver);
            _actions = new Actions(driver);
        }

        /// <summary>
        /// Safe click with wait
        /// </summary>
        public void Click(By locator)
        {
            var element = _waitHelper.WaitForElementClickable(locator);
            element.Click();
        }

        /// <summary>
        /// Click using JavaScript (useful for hidden elements)
        /// </summary>
        public void ClickViaJavaScript(By locator)
        {
            var element = _waitHelper.WaitForElementExists(locator);
            IJavaScriptExecutor js = (IJavaScriptExecutor)_driver;
            js.ExecuteScript("arguments[0].click();", element);
        }

        /// <summary>
        /// Type text with clear first
        /// </summary>
        public void EnterText(By locator, string text)
        {
            var element = _waitHelper.WaitForElementVisible(locator);
            element.Clear();
            element.SendKeys(text);
        }

        /// <summary>
        /// Get text from element
        /// </summary>
        public string GetText(By locator)
        {
            var element = _waitHelper.WaitForElementVisible(locator);
            return element.Text;
        }

        /// <summary>
        /// Get attribute value
        /// </summary>
        public string GetAttribute(By locator, string attributeName)
        {
            var element = _waitHelper.WaitForElementVisible(locator);
            return element.GetAttribute(attributeName) ?? string.Empty;
        }

        /// <summary>
        /// Check if element is displayed
        /// </summary>
        public bool IsDisplayed(By locator)
        {
            try
            {
                return _driver.FindElement(locator).Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        /// <summary>
        /// Check if element is enabled
        /// </summary>
        public bool IsEnabled(By locator)
        {
            try
            {
                return _driver.FindElement(locator).Enabled;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        /// <summary>
        /// Select dropdown by visible text
        /// </summary>
        public void SelectByText(By locator, string text)
        {
            var element = _waitHelper.WaitForElementVisible(locator);
            var select = new SelectElement(element);
            select.SelectByText(text);
        }

        /// <summary>
        /// Select dropdown by value
        /// </summary>
        public void SelectByValue(By locator, string value)
        {
            var element = _waitHelper.WaitForElementVisible(locator);
            var select = new SelectElement(element);
            select.SelectByValue(value);
        }

        /// <summary>
        /// Select dropdown by index
        /// </summary>
        public void SelectByIndex(By locator, int index)
        {
            var element = _waitHelper.WaitForElementVisible(locator);
            var select = new SelectElement(element);
            select.SelectByIndex(index);
        }

        /// <summary>
        /// Hover over element
        /// </summary>
        public void HoverOver(By locator)
        {
            var element = _waitHelper.WaitForElementVisible(locator);
            _actions.MoveToElement(element).Perform();
        }

        /// <summary>
        /// Double click
        /// </summary>
        public void DoubleClick(By locator)
        {
            var element = _waitHelper.WaitForElementClickable(locator);
            _actions.DoubleClick(element).Perform();
        }

        /// <summary>
        /// Right click (context click)
        /// </summary>
        public void RightClick(By locator)
        {
            var element = _waitHelper.WaitForElementClickable(locator);
            _actions.ContextClick(element).Perform();
        }

        /// <summary>
        /// Scroll to element
        /// </summary>
        public void ScrollToElement(By locator)
        {
            var element = _waitHelper.WaitForElementExists(locator);
            IJavaScriptExecutor js = (IJavaScriptExecutor)_driver;
            js.ExecuteScript("arguments[0].scrollIntoView(true);", element);
        }

        /// <summary>
        /// Drag and drop
        /// </summary>
        public void DragAndDrop(By sourceLocator, By targetLocator)
        {
            var source = _waitHelper.WaitForElementVisible(sourceLocator);
            var target = _waitHelper.WaitForElementVisible(targetLocator);
            _actions.DragAndDrop(source, target).Perform();
        }

        /// <summary>
        /// Upload file
        /// </summary>
        public void UploadFile(By locator, string filePath)
        {
            var element = _waitHelper.WaitForElementExists(locator);
            element.SendKeys(filePath);
        }

        /// <summary>
        /// Switch to iframe by index
        /// </summary>
        public void SwitchToIframe(int index)
        {
            _driver.SwitchTo().Frame(index);
        }

        /// <summary>
        /// Switch to iframe by element
        /// </summary>
        public void SwitchToIframe(By locator)
        {
            var element = _waitHelper.WaitForElementVisible(locator);
            _driver.SwitchTo().Frame(element);
        }

        /// <summary>
        /// Switch back to default content
        /// </summary>
        public void SwitchToDefaultContent()
        {
            _driver.SwitchTo().DefaultContent();
        }

        /// <summary>
        /// Accept alert
        /// </summary>
        public void AcceptAlert()
        {
            var alert = _waitHelper.WaitForAlert();
            alert.Accept();
        }

        /// <summary>
        /// Dismiss alert
        /// </summary>
        public void DismissAlert()
        {
            var alert = _waitHelper.WaitForAlert();
            alert.Dismiss();
        }

        /// <summary>
        /// Get alert text
        /// </summary>
        public string GetAlertText()
        {
            var alert = _waitHelper.WaitForAlert();
            return alert.Text;
        }

        /// <summary>
        /// Execute JavaScript
        /// </summary>
        public object ExecuteScript(string script, params object[] args)
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)_driver;
            return js.ExecuteScript(script, args);
        }

        /// <summary>
        /// Get all elements matching locator
        /// </summary>
        public IReadOnlyCollection<IWebElement> GetElements(By locator)
        {
            return _driver.FindElements(locator);
        }

        /// <summary>
        /// Check if checkbox is selected
        /// </summary>
        public bool IsSelected(By locator)
        {
            var element = _waitHelper.WaitForElementVisible(locator);
            return element.Selected;
        }

        /// <summary>
        /// Clear text field
        /// </summary>
        public void ClearField(By locator)
        {
            var element = _waitHelper.WaitForElementVisible(locator);
            element.Clear();
        }
    }
}
