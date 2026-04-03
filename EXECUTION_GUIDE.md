# Test Execution Guide

## Quick Start

### Prerequisites Check
```bash
# Verify .NET installation
dotnet --version
# Should show 8.0 or higher

# Verify project structure
ls -la
# Should see DemoQA.AutomationFramework.csproj
```

### Initial Setup
```bash
# Step 1: Restore dependencies
dotnet restore

# Step 2: Build project
dotnet build

# Step 3: Run tests
dotnet test
```

## Execution Options

### 1. Run All Tests
```bash
dotnet test
```
**Output**: Executes all feature files
**Duration**: ~5-10 minutes depending on network

### 2. Run Specific Feature File
```bash
# Run Text Box tests
dotnet test --filter "FullyQualifiedName~TextBoxForm"

# Run Web Tables tests
dotnet test --filter "FullyQualifiedName~WebTables"

# Run Date Picker tests
dotnet test --filter "FullyQualifiedName~DatePicker"

# Run Alerts tests
dotnet test --filter "FullyQualifiedName~Alerts"

# Run File Upload/Download tests
dotnet test --filter "FullyQualifiedName~FileUploadDownload"

# Run Practice Form tests
dotnet test --filter "FullyQualifiedName~PracticeForm"
```

### 3. Run by Tags
```bash
# Run smoke tests only
dotnet test --filter "TestCategory=smoke"

# Run form tests
dotnet test --filter "TestCategory=forms"

# Run table tests
dotnet test --filter "TestCategory=tables"

# Run alert tests
dotnet test --filter "TestCategory=alerts"

# Run upload tests
dotnet test --filter "TestCategory=upload"
```

### 4. Run Specific Scenario
```bash
# Run by scenario name
dotnet test --filter "FullyQualifiedName~Successfully_submit_text_box_form"
```

## Configuration Options

### Modify Test Execution Settings

Edit `Configuration/appsettings.json`:

#### Run in Headless Mode
```json
{
  "AppSettings": {
    "Headless": true
  }
}
```

#### Change Browser
```json
{
  "AppSettings": {
    "Browser": "Firefox"  // Options: Chrome, Firefox, Edge
  }
}
```

#### Adjust Timeouts
```json
{
  "AppSettings": {
    "ImplicitWait": 15,
    "ExplicitWait": 30,
    "PageLoadTimeout": 45
  }
}
```