Feature: Text Box Form Submission
  As a user of DemoQA
  I want to fill and submit the text box form
  So that I can verify my data is correctly displayed

  Background:
    Given I am on the DemoQA home page
    And I navigate to the Elements section
    And I navigate to Text Box page

  @smoke @forms
  Scenario: Successfully submit text box form with valid data
    When I enter full name "John Doe"
    And I enter email "john.doe@example.com"
    And I enter current address "123 Main Street, New York, NY 10001"
    And I enter permanent address "456 Park Avenue, New York, NY 10002"
    And I click the submit button
    Then the output should be displayed
    And the output should contain name "John Doe"
    And the output should contain email "john.doe@example.com"

  @forms @validation
  Scenario: Verify form submission with all fields populated
    When I fill the text box form with following data:
      | Full Name         | John Doe         |
      | Email             | john@example.com |
      | Current Address   | 123 Main St      |
      | Permanent Address | 456 Elm St       |
    And I submit the form
    Then the submitted data should be displayed correctly

  @forms
  Scenario Outline: Submit form with different user data
    When I enter full name "<fullName>"
    And I enter email "<email>"
    And I enter current address "<currentAddress>"
    And I enter permanent address "<permanentAddress>"
    And I click the submit button
    Then the output should contain name "<fullName>"
    And the output should contain email "<email>"

    Examples:
      | fullName      | email                  | currentAddress          | permanentAddress       |
      | Alice Johnson | alice@example.com      | 111 Oak St, Boston, MA  | 222 Elm St, Boston, MA |
      | Bob Williams  | bob.williams@test.com  | 333 Pine Rd, Miami, FL  | 444 Maple Dr, Miami, FL|
