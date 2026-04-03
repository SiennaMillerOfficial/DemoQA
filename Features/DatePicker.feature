Feature: Date Picker Interaction
  As a user of DemoQA
  I want to select dates using the date picker
  So that I can verify date selection functionality

  Background:
    Given I am on the DemoQA home page
    And I navigate to the Widgets section
    And I navigate to Date Picker page

  @smoke @datepicker
  Scenario: Select a specific date from date picker
    When I select date "January", "2025", "15"
    Then the selected date should be displayed as "01/15/2025"

  @datepicker
  Scenario Outline: Select multiple dates
    When I select date "<month>", "<year>", "<day>"
    Then the date picker should show the selected date

    Examples:
      | month     | year | day |
      | March     | 2024 | 10  |
      | June      | 2025 | 25  |
      | December  | 2026 | 31  |

  @datepicker
  Scenario: Verify current date is pre-selected
    Then the date picker should have a default date selected
