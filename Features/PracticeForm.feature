Feature: Student Registration Form
  As a student
  I want to fill and submit the practice registration form
  So that I can register my information successfully

  Background:
    Given I am on the DemoQA home page
    And I navigate to the Forms section
    And I navigate to Practice Form page

  @smoke @forms @registration
  Scenario: Successfully submit student registration form
    When I fill the registration form with:
      | Field           | Value                |
      | First Name      | John                 |
      | Last Name       | Smith                |
      | Email           | john.smith@email.com |
      | Gender          | Male                 |
      | Hobbies         | Sports,Reading       |
      | Mobile          | 9876543210           |
      | Date of Birth   | January,1995,15      |
      | Subjects        | Computer Science     |
      | Current Address | 123 Test Street      |
      | State           | NCR                  |
      | City            | Delhi                |
    And I submit the registration form
    Then the confirmation modal should be displayed
    And the modal should show "Thanks for submitting the form"

  @forms @registration
  Scenario: Submit registration with minimal required fields
    When I fill the registration form with:
      | Field           | Value                |
      | First Name      | John                 |
      | Last Name       | Smith                |
      | Gender          | Male                 |
      | Mobile          | 9876543210           |
    And I submit the registration form
    Then the form should be submitted successfully

  @forms @validation
  Scenario: Verify form validation for required fields
    When I submit the registration form
    Then the form should not be submitted


  Scenario Outline: Register multiple students
    When I fill the registration form with:
      | Field      | Value       |
      | First Name | <firstName> |
      | Last Name  | <lastName>  |
      | Email      | <email>     |
      | Gender     | <gender>    |
      | Mobile     | <mobile>    |
    And I submit the registration form
    Then the confirmation should display the student name "<firstName> <lastName>"

    Examples:
      | firstName | lastName | email              | gender | mobile     |
      | Alice     | Johnson  | alice@test.com     | Female | 1111111111 |
      | Bob       | Williams | bob@test.com       | Male   | 2222222222 |
      | Carol     | Davis    | carol@test.com     | Female | 3333333333 |

