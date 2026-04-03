using TechTalk.SpecFlow;
using NUnit.Framework;
using DemoQA.AutomationFramework.Drivers;
using DemoQA.AutomationFramework.Utilities;
using DemoQA.AutomationFramework.Configuration;

namespace DemoQA.AutomationFramework.Hooks
{
    [Binding]
    public class Hooks
    {
        private readonly ScenarioContext _scenarioContext;

        public Hooks(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [BeforeTestRun]
        public static void BeforeTestRun()
        {
            Console.WriteLine("========================");
            Console.WriteLine("Test Execution Started");
            Console.WriteLine($"Browser: {ConfigurationManager.Instance.GetBrowser()}");
            Console.WriteLine($"Base URL: {ConfigurationManager.Instance.GetBaseUrl()}");
            Console.WriteLine("========================");
        }

        [BeforeScenario]
        public void BeforeScenario()
        {
            Console.WriteLine($"\n--- Starting Scenario: {_scenarioContext.ScenarioInfo.Title} ---");
            // Driver is initialized lazily when first accessed
        }

        [AfterScenario]
        public void AfterScenario()
        {
            try
            {
                if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
                {
                    Console.WriteLine($"Scenario Failed: {_scenarioContext.ScenarioInfo.Title}");
                    
                    if (ConfigurationManager.Instance.TakeScreenshotOnFailure())
                    {
                        TakeScreenshot();
                    }
                }
                else
                {
                    Console.WriteLine($"Scenario Passed: {_scenarioContext.ScenarioInfo.Title}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AfterScenario: {ex.Message}");
            }
            finally
            {
                // Clean up driver after each scenario
                DriverManager.QuitDriver();
                Console.WriteLine($"--- Completed Scenario: {_scenarioContext.ScenarioInfo.Title} ---\n");
            }
        }

        [AfterTestRun]
        public static void AfterTestRun()
        {
            Console.WriteLine("========================");
            Console.WriteLine("Test Execution Completed");
            Console.WriteLine("========================");
        }

        private void TakeScreenshot()
        {
            try
            {
                var screenshotHelper = new ScreenshotHelper(DriverManager.Driver);
                string scenarioName = _scenarioContext.ScenarioInfo.Title.Replace(" ", "_");
                string screenshotPath = screenshotHelper.TakeScreenshot(scenarioName);
                Console.WriteLine($"Screenshot saved: {screenshotPath}");
                
                // Attach to SpecFlow report if possible
                _scenarioContext.Add("Screenshot", screenshotPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to take screenshot: {ex.Message}");
            }
        }
    }
}
