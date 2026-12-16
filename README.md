# DemoQA Automation Framework

A robust, scalable BDD automation framework built with C# + Selenium WebDriver + SpecFlow (Gherkin) for testing https://demoqa.com

## 🎯 Project Overview

This framework implements comprehensive test automation for DemoQA using industry best practices and design patterns. It covers various web UI automation scenarios including form interactions, table operations, date pickers, alerts handling, and file operations.

## 🏗️ Framework Architecture

### Design Pattern: Page Object Model (POM)
The framework strictly follows POM with clear separation of concerns:

```
DemoQA.AutomationFramework/
├── Configuration/        # Configuration management
├── Drivers/             # WebDriver initialization and management
├── Pages/               # Page Object classes
├── Models/              # Data models and test data objects
├── Components/          # Reusable UI components
├── Utilities/           # Helper classes and utilities
├── Features/            # Gherkin feature files (BDD scenarios)
├── StepDefinitions/     # Step definition classes
├── Hooks/               # Test lifecycle hooks
└── Reports/             # Test execution reports and screenshots
```

## 🔑 Key Features

### 1. Dynamic Element Identification
**No PageFactory or [FindsBy] annotations used**. Instead, the framework implements:

- **DynamicElementLocator class**: Runtime element identification using multiple strategies
  - Find by Label text
  - Find by ID, Name, CSS, XPath
  - Find by visible text content
  - Intelligent fallback mechanism

### 2. Robust Synchronization
**No Thread.Sleep()** - All waits are explicit and condition-based:

- WaitForElementVisible
- WaitForElementClickable
- WaitForTextInElement
- WaitForAlertPresent
- WaitForUrlContains
- And more...

### 3. Semantic and Stable Locators
Element identification prioritizes:
1. IDs and Names (most stable)
2. ARIA attributes and labels (semantic)
3. Data attributes
4. CSS selectors (when needed)
5. XPath (minimal usage, only when necessary)

### 4. Reusable Actions
Centralized element interaction methods in `ElementActions` class:
- Click (with wait)
- EnterText (clear + type)
- SelectDropdown
- HoverOver
- DragAndDrop
- UploadFile
- HandleAlerts
- ExecuteJavaScript

## 🧪 Test Coverage

The framework implements **7 comprehensive test scenarios** covering:

### 1. **Text Box Form Submission** (`TextBoxForm.feature`)
- Form data entry and validation
- Multiple user data scenarios
- Output verification

### 2. **Web Tables Management** (`WebTables.feature`)
- Add new records to table
- Search and filter functionality
- Table sorting
- Pagination
- CRUD operations

### 3. **Date Picker Interaction** (`DatePicker.feature`)
- Calendar date selection
- Date and time picker
- Multiple date formats
- Default date verification

### 4. **Alerts and Popups** (`Alerts.feature`)
- Simple alerts
- Confirmation alerts (Accept/Dismiss)
- Prompt alerts with input
- Timer-based alerts

### 5. **File Upload/Download** (`FileUploadDownload.feature`)
- File upload with validation
- File download verification
- Multiple file types support

### 6. **Student Registration Form** (`PracticeForm.feature`)
- Comprehensive form with multiple field types
- Radio buttons, checkboxes, dropdowns
- Date picker integration
- Form validation
- Confirmation modal verification

### 7. **Multi-Page Navigation**
All tests demonstrate multi-page navigation with data sharing between steps using ScenarioContext.

## 📋 Prerequisites

- .NET 8.0 SDK or higher
- Visual Studio 2022 or VS Code
- Chrome browser (ChromeDriver included via NuGet)
- Git (for cloning)

## 🚀 Setup Instructions

### 1. Clone the repository
```bash
git clone https://github.com/SiennaMillerOfficial/DemoQA.git
cd DemoQA
```

### 2. Restore NuGet Packages
```bash
dotnet restore
```

### 3. Build the Project
```bash
dotnet build
```

### 4. Configuration (Optional)
Edit `Configuration/appsettings.json` to customize:
```json
{
  "AppSettings": {
    "BaseUrl": "https://demoqa.com",
    "Browser": "Chrome",
    "ImplicitWait": 10,
    "ExplicitWait": 20,
    "Headless": false,
    "TakeScreenshotOnFailure": true
  }
}
```

## 🏃 Execution

### Run All Tests
```bash
dotnet test
```

### Run Specific Feature
```bash
dotnet test --filter "FullyQualifiedName~TextBoxForm"
```

### Run Tests by Tag
```bash
dotnet test --filter "TestCategory=smoke"
```

### Run in Headless Mode
Update `appsettings.json`:
```json
"Headless": true
```

## 🔧 Framework Structure Details

### Configuration Management
- **ConfigurationManager**: Singleton pattern for configuration access
- Centralized settings management
- Environment-specific configurations

### Driver Management
- **DriverFactory**: Creates browser instances
- **DriverManager**: Manages driver lifecycle
- Lazy initialization
- Thread-safe singleton implementation

### Dynamic Locator Strategy
The framework's core strength is the `DynamicElementLocator`:

```csharp
// Finds element by trying multiple strategies automatically
   public By ByButtonText(string text) => By.XPath(
     $"//button[normalize-space(text())='{text}'] | " +
     $"//input[@type='button' and @value='{text}'] | " +
     $"//input[@type='submit' and @value='{text}']"
   );
```

### Wait Strategy
All waits use `WebDriverWait` with configurable timeout:

```csharp
public IWebElement WaitForElementClickable(By locator)
{
    return _wait.Until(driver =>
    {
        var element = driver.FindElement(locator);
        return element.Displayed && element.Enabled ? element : null;
    });
}
```

### Page Object Pattern
Each page inherits from `BasePage`:

```csharp
public class TextBoxPage : BasePage
{
    private By FullNameInput => Locator.ById("userName");
    
    public void EnterFullName(string fullName)
    {
        Actions.EnterText(FullNameInput, fullName);
    }
}
```

## 🎨 BDD Structure

### Feature Files (Gherkin)
```gherkin
Feature: Text Box Form Submission
  
  @smoke @forms
  Scenario: Successfully submit text box form
    Given I am on the DemoQA home page
    When I enter full name "John Doe"
    And I click the submit button
    Then the output should contain name "John Doe"
```

### Step Definitions
```csharp
[When(@"I enter full name ""(.*)""")]
public void WhenIEnterFullName(string fullName)
{
    _textBoxPage.EnterFullName(fullName);
}
```

### Hooks
- `BeforeTestRun`: Setup before all tests
- `BeforeScenario`: Initialize for each scenario
- `AfterScenario`: Cleanup and screenshot on failure
- `AfterTestRun`: Final cleanup

## 🛠️ Customization

### Adding New Pages
1. Create page class in `/Pages/`
2. Inherit from `BasePage`
3. Define locators using semantic attributes
4. Implement page actions

```csharp
public class NewPage : BasePage
{
    private By ElementLocator => By.Id("elementId");
    
    public NewPage(IWebDriver driver) : base(driver) { }
    
    public void PerformAction()
    {
        Actions.Click(ElementLocator);
    }
}
```

### Adding New Test Scenarios
1. Create `.feature` file in `/Features/`
2. Write Gherkin scenarios
3. Create step definitions in `/StepDefinitions/`
4. Implement page interactions

### Extending Locator Strategies
Add new strategies to `DynamicElementLocator`:

```csharp

public By ByLabel(string labelText) => By.XPath($"//label[normalize-space(text())='{labelText}']");

```