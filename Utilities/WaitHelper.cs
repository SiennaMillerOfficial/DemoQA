using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using DemoQA.AutomationFramework.Configuration;

namespace DemoQA.AutomationFramework.Utilities
{
    public class WaitHelper
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public WaitHelper(IWebDriver driver)
        {
            _driver = driver;
            int timeout = ConfigurationManager.Instance.GetExplicitWait();
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(timeout))
            {
                PollingInterval = TimeSpan.FromMilliseconds(500)
            };
        }

        /// <summary>
        /// Wait for element to be visible
        /// </summary>
        public IWebElement WaitForElementVisible(By locator)
        {
            try
            {
                return _wait.Until(driver =>
                {
                    var element = driver.FindElement(locator);
                    return element.Displayed ? element : null;
                });
            }
            catch (WebDriverTimeoutException)
            {
                throw new WebDriverTimeoutException($"Element not visible after {_wait.Timeout.TotalSeconds} seconds: {locator}");
            }
        }

        /// <summary>
        /// Wait for element to be clickable
        /// </summary>
        public IWebElement WaitForElementClickable(By locator)
        {
            try
            {
                return _wait.Until(driver =>
                {
                    var element = driver.FindElement(locator);
                    return element.Displayed && element.Enabled ? element : null;
                });
            }
            catch (WebDriverTimeoutException)
            {
                throw new WebDriverTimeoutException($"Element not clickable after {_wait.Timeout.TotalSeconds} seconds: {locator}");
            }
        }

        /// <summary>
        /// Wait for element to exist in DOM
        /// </summary>
        public IWebElement WaitForElementExists(By locator)
        {
            try
            {
                return _wait.Until(driver => driver.FindElement(locator));
            }
            catch (WebDriverTimeoutException)
            {
                throw new WebDriverTimeoutException($"Element does not exist after {_wait.Timeout.TotalSeconds} seconds: {locator}");
            }
        }

        /// <summary>
        /// Wait for element to be invisible
        /// </summary>
        public bool WaitForElementInvisible(By locator)
        {
            try
            {
                return _wait.Until(driver =>
                {
                    try
                    {
                        var element = driver.FindElement(locator);
                        return !element.Displayed;
                    }
                    catch (NoSuchElementException)
                    {
                        return true;
                    }
                });
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        /// <summary>
        /// Wait for text to be present in element
        /// </summary>
        public bool WaitForTextInElement(By locator, string text)
        {
            try
            {
                return _wait.Until(driver =>
                {
                    var element = driver.FindElement(locator);
                    return element.Text.Contains(text);
                });
            }
            catch (WebDriverTimeoutException)
            {
                throw new WebDriverTimeoutException($"Text '{text}' not found in element after {_wait.Timeout.TotalSeconds} seconds");
            }
        }

        /// <summary>
        /// Wait for alert to be present
        /// </summary>
        public IAlert WaitForAlert()
        {
            try
            {
                return _wait.Until(driver => driver.SwitchTo().Alert());
            }
            catch (WebDriverTimeoutException)
            {
                throw new WebDriverTimeoutException($"Alert not present after {_wait.Timeout.TotalSeconds} seconds");
            }
        }

        /// <summary>
        /// Wait for page title to contain text
        /// </summary>
        public bool WaitForTitleContains(string title)
        {
            try
            {
                return _wait.Until(driver => driver.Title.Contains(title));
            }
            catch (WebDriverTimeoutException)
            {
                throw new WebDriverTimeoutException($"Page title does not contain '{title}' after {_wait.Timeout.TotalSeconds} seconds");
            }
        }

        /// <summary>
        /// Wait for URL to contain text
        /// </summary>
        public bool WaitForUrlContains(string urlPart)
        {
            try
            {
                return _wait.Until(driver => driver.Url.Contains(urlPart));
            }
            catch (WebDriverTimeoutException)
            {
                throw new WebDriverTimeoutException($"URL does not contain '{urlPart}' after {_wait.Timeout.TotalSeconds} seconds");
            }
        }

        /// <summary>
        /// Wait for element attribute to contain value
        /// </summary>
        public bool WaitForAttributeContains(By locator, string attribute, string value)
        {
            try
            {
                return _wait.Until(driver =>
                {
                    var element = driver.FindElement(locator);
                    var attrValue = element.GetAttribute(attribute);
                    return attrValue != null && attrValue.Contains(value);
                });
            }
            catch (WebDriverTimeoutException)
            {
                throw new WebDriverTimeoutException($"Attribute '{attribute}' does not contain '{value}' after {_wait.Timeout.TotalSeconds} seconds");
            }
        }

        /// <summary>
        /// Wait for condition with custom timeout
        /// </summary>
        public T WaitForCondition<T>(Func<IWebDriver, T> condition, int timeoutInSeconds)
        {
            var customWait = new WebDriverWait(_driver, TimeSpan.FromSeconds(timeoutInSeconds));
            return customWait.Until(condition);
        }

        /// <summary>
        /// Wait for element to be stale (useful after page updates)
        /// </summary>
        public bool WaitForStaleness(IWebElement element)
        {
            try
            {
                return _wait.Until(driver =>
                {
                    try
                    {
                        _ = element.Enabled;
                        return false;
                    }
                    catch (StaleElementReferenceException)
                    {
                        return true;
                    }
                });
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        /// <summary>
        /// Wait for number of elements to be a certain count
        /// </summary>
        public IReadOnlyCollection<IWebElement> WaitForElementsCount(By locator, int expectedCount)
        {
            try
            {
                return _wait.Until(driver =>
                {
                    var elements = driver.FindElements(locator);
                    return elements.Count == expectedCount ? elements : null;
                });
            }
            catch (WebDriverTimeoutException)
            {
                throw new WebDriverTimeoutException($"Expected {expectedCount} elements but condition not met after {_wait.Timeout.TotalSeconds} seconds");
            }
        }
    }
}
