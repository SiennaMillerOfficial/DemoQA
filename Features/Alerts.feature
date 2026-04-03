Feature: Alerts and Popups Handling
  As a user of DemoQA
  I want to handle different types of alerts
  So that I can interact with JavaScript alerts properly

  Background:
    Given I am on the DemoQA home page
    And I navigate to the Alerts Frame Windows section
    And I navigate to Alerts page

  @smoke @alerts
  Scenario: Handle simple alert
    When I click on the alert button
    Then an alert should be displayed
    When I accept the alert
    Then the alert should be closed

  @alerts
  Scenario: Handle confirmation alert - Accept
    When I click on the confirm button
    Then a confirmation alert should appear
    When I accept the confirmation alert
    Then the result should show "You selected Ok"

  @alerts
  Scenario: Handle confirmation alert - Dismiss
    When I click on the confirm button
    Then a confirmation alert should appear
    When I dismiss the confirmation alert
    Then the result should show "You selected Cancel"

  @alerts @prompt
  Scenario: Handle prompt alert with input
    When I click on the prompt button
    And I enter "Test User" in the prompt
    Then the prompt result should display "You entered Test User"

  @alerts
  Scenario Outline: Enter different values in prompt
    When I click on the prompt button
    And I enter "<input>" in the prompt
    Then the prompt result should contain "<input>"

    Examples:
      | input          |
      | John Doe       |
      | Test123        |
      | Special@Char   |

  @alerts @timer
  Scenario: Handle timer-based alert
    When I click on the timer alert button
    And I wait for the timer alert to appear
    Then the alert should appear after delay
    When I accept the alert
    Then the alert should be closed
