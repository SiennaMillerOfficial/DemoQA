Feature: Web Tables Management
  As a user of DemoQA
  I want to manage records in web tables
  So that I can add, search, and validate table data

  Background:
    Given I am on the DemoQA home page
    And I navigate to the Elements section
    And I navigate to Web Tables page

  @smoke @tables
  Scenario: Add a new record to the web table
    When I click the Add button
    And I fill the registration form with following details:
      | Field      | Value              |
      | First Name | Michael            |
      | Last Name  | Brown              |
      | Email      | michael@test.com   |
      | Age        | 35                 |
      | Salary     | 75000              |
      | Department | Sales              |
    And I submit the Web Tables form
    And I search for "Michael"
    Then the search results should contain "Michael"
    And the table should show 1 record

  @tables @search
  Scenario: Search for an existing record
    When I add a new record with first name "Sarah" and last name "Connor"
    And I search for "Sarah"
    Then the search results should contain "Sarah"
    And the table should show 1 record

  @tables
  Scenario: Verify table has default records
    Then the web table should have at least 3 records

  @tables @crud
  Scenario: Add and delete a record
    When I add a new record with details:
      | Field      | Value              |
      | First Name | TestUser           |
      | Last Name  | Automation         |
      | Email      | test@automation.com|
      | Age        | 28                 |
      | Salary     | 60000              |
      | Department | QA                 |
    And I search for "TestUser"
    Then the record should be present in the table
    When I delete the first record
    And I clear the search
    And I search for "TestUser"
    Then the table should show no records

  @tables @sorting
  Scenario: Sort table by column
    When I click on the First Name header
    Then the table should be sorted

  @tables @pagination
  Scenario: Verify pagination functionality
    When I select "5" rows per page
    Then the table should display maximum 5 records

  @tables @pagination
  Scenario: Verify pagination with next and previous buttons
    When I select "5" rows per page
    And I add 7 records to the web table
    Then the table should display maximum 5 records
    And the Next button should be enabled
    When I click on Next page
    Then the table should display remaining records
    When I click on Previous page
    Then the table should display maximum 5 records

