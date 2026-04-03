# Framework Architecture Documentation

## Overview
This document provides detailed architectural insights into the DemoQA Automation Framework.

## Architecture Diagram

```
┌─────────────────────────────────────────────────────────────┐
│                     Test Execution Layer                    │
│                  (SpecFlow + NUnit Runner)                  │
└────────────────────────┬────────────────────────────────────┘
                         │
┌────────────────────────▼────────────────────────────────────┐
│                   Feature Files (BDD)                       │
│              Gherkin Scenarios & Examples                   │
└────────────────────────┬────────────────────────────────────┘
                         │
┌────────────────────────▼────────────────────────────────────┐
│                  Step Definitions Layer                     │
│         Bindings between Gherkin and Page Objects           │
└──────┬──────────────────────────────────────────────────────┘
       │
       ├─────────────────┐
       │                 │
┌──────▼──────┐  ┌──────▼──────────────────────────────┐
│   Hooks     │  │      Page Object Layer              │
│  (Setup/    │  │  - HomePage                         │
│  Teardown)  │  │  - TextBoxPage                      │
└─────────────┘  │  - WebTablesPage                    │
                 │  - DatePickerPage                   │
                 │  - AlertsPage                       │
                 │  - UploadDownloadPage               │
                 │  - PracticeFormPage                 │
                 └──────┬──────────────────────────────┘
                        │
                 ┌──────▼──────────────────────────────┐
                 │    Component Layer                  │
                 │  - LeftMenuComponent                │
                 └──────┬──────────────────────────────┘
                        │
┌───────────────────────▼────────────────────────────────────┐
│                   Utilities Layer                          │
│  - DynamicElementLocator (Core locator strategy)          │
│  - WaitHelper (Explicit wait mechanisms)                  │
│  - ElementActions (Reusable actions)                      │
│  - ScreenshotHelper (Screenshot capture)                  │
└────────────────────────┬───────────────────────────────────┘
                         │
┌────────────────────────▼────────────────────────────────────┐
│                  Driver Management Layer                    │
│  - DriverFactory (Browser instance creation)               │
│  - DriverManager (Lifecycle management)                    │
└────────────────────────┬───────────────────────────────────┘
                         │
┌────────────────────────▼────────────────────────────────────┐
│                Configuration Layer                          │
│  - ConfigurationManager (Settings management)              │
│  - appsettings.json (Configuration file)                   │
└─────────────────────────────────────────────────────────────┘
```

## Design Patterns

### 1. Page Object Model (POM)
**Purpose**: Separate test logic from page structure

**Implementation**:
- Each page is represented by a class
- Page elements are private properties
- Public methods expose page actions
- Inheritance from BasePage for common functionality

**Benefits**:
- Single Responsibility Principle
- Reusability across tests
- Easy maintenance
- Clear test structure

### 2. Singleton Pattern
**Used In**: DriverManager, ConfigurationManager

**Purpose**: Ensure single instance throughout test execution

**Implementation**:
```csharp
private static IWebDriver? _driver;
private static readonly object _lock = new object();

public static IWebDriver Driver
{
    get
    {
        if (_driver == null)
        {
            lock (_lock)
            {
                if (_driver == null)
                {
                    InitializeDriver();
                }
            }
        }
        return _driver!;
    }
}
```

### 3. Factory Pattern
**Used In**: DriverFactory

**Purpose**: Create browser instances based on configuration

**Implementation**:
```csharp
public static IWebDriver CreateDriver(string browserType, bool headless)
{
    return browserType.ToLower() switch
    {
        "chrome" => new ChromeDriver(chromeOptions),
        "firefox" => new FirefoxDriver(firefoxOptions),
        "edge" => new EdgeDriver(edgeOptions),
        _ => throw new ArgumentException($"Browser '{browserType}' not supported")
    };
}
```

### 4. Strategy Pattern
**Used In**: DynamicElementLocator

**Purpose**: Multiple element location strategies with runtime selection

**Implementation**:
```csharp
   public By ByButtonText(string text) => By.XPath(
      $"//button[normalize-space(text())='{text}'] | " +
      $"//input[@type='button' and @value='{text}'] | " +
      $"//input[@type='submit' and @value='{text}']"
   );
```

## Key Components

### Dynamic Element Locator
The heart of the framework's element identification strategy.

**Features**:
- Runtime element discovery
- Multiple fallback strategies


### Wait Helper
Implements robust synchronization using explicit waits.

**Key Methods**:
- `WaitForElementVisible`: Element is rendered and visible
- `WaitForElementClickable`: Element is visible and enabled
- `WaitForElementExists`: Element is present in DOM
- `WaitForTextInElement`: Specific text appears in element
- `WaitForAlertPresent`: JavaScript alert is displayed
- `WaitForUrlContains`: URL contains specific text

**Configuration**:
- Default timeout: 20 seconds (configurable)
- Polling interval: 500ms
- Custom timeouts supported

### Element Actions
Centralized interaction methods with built-in waits.

**Categories**:
1. **Click Actions**: Click, DoubleClick, RightClick
2. **Input Actions**: EnterText, ClearField
3. **Selection Actions**: SelectByText, SelectByValue, SelectByIndex
4. **Mouse Actions**: HoverOver, DragAndDrop
5. **Alert Actions**: AcceptAlert, DismissAlert, GetAlertText
6. **File Actions**: UploadFile
7. **Frame Actions**: SwitchToIframe, SwitchToDefaultContent
8. **JavaScript Actions**: ExecuteScript

## Data Flow

### Test Execution Flow
```
1. BeforeTestRun Hook
   ↓
2. BeforeScenario Hook
   ↓
3. Given Steps (Page Navigation)
   ↓
4. When Steps (Actions)
   ↓
5. Then Steps (Assertions)
   ↓
6. AfterScenario Hook (Screenshot on failure)
   ↓
7. Driver Cleanup
   ↓
8. AfterTestRun Hook
```

### Element Interaction Flow
```
Test Step
  ↓
Step Definition
  ↓
Page Object Method
  ↓
ElementActions/DynamicLocator
  ↓
WaitHelper (Explicit Wait)
  ↓
WebDriver (Browser Action)
```

## Configuration Management

### Configuration Hierarchy
```
appsettings.json
  ↓
ConfigurationManager (Singleton)
  ↓
Runtime Configuration Values
  ↓
Driver/Page/Utility Classes
```

### Configuration Categories
1. **Browser Settings**: Type, Headless mode
2. **Timeout Settings**: Implicit, Explicit, Page load
3. **Test Settings**: Screenshots, Logging
4. **Test Data**: Default user information

## Error Handling Strategy

### Levels of Error Handling

1. **Driver Level**:
   - Retry mechanisms for stale elements
   - Graceful driver cleanup

2. **Wait Level**:
   - Timeout exceptions with detailed messages
   - Element state verification

3. **Page Level**:
   - Action validation
   - Element existence checks

4. **Test Level**:
   - Assertion failures
   - Screenshot capture
   - Detailed error logging

## Scalability Considerations

### Adding New Test Suites
1. Create new feature file
2. Add step definitions
3. Create/reuse page objects
4. No changes needed to core framework

### Supporting New Browsers
1. Add browser case to DriverFactory
2. Include browser driver NuGet package
3. Update configuration options

### Adding New Element Strategies
1. Add method to DynamicElementLocator
3. No changes to existing tests

## Performance Optimization

### Current Optimizations
1. **Lazy Driver Initialization**: Driver created only when needed
2. **Smart Waits**: Condition-based, not time-based
3. **Element Caching**: Where appropriate in page objects
4. **Minimal XPath**: Faster CSS/ID locators preferred
