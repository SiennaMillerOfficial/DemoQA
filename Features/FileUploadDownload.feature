Feature: File Upload and Download
  As a user of DemoQA
  I want to upload and download files
  So that I can verify file handling functionality

  Background:
    Given I am on the DemoQA home page
    And I navigate to the Elements section
    And I navigate to Upload and Download page

  @smoke @upload
  Scenario: Upload a file successfully
    Given I have a test file "sample.txt"
    When I upload the file
    Then the uploaded file path should display "sample.txt"

  @upload
  Scenario: Upload different file types
    Given I have a test file "document.pdf"
    When I upload the file
    Then the file should be uploaded successfully
    And the uploaded file name should be displayed

  @download
  Scenario: Download a file successfully
    When I click the download button
    Then the file should be downloaded
    And the downloaded file should exist in downloads folder

  @upload @download
  Scenario: Upload and verify file, then download another
    Given I have a test file "test-data.csv"
    When I upload the file
    Then the uploaded file path should contain "test-data.csv"
    When I click the download button
    Then a file should be downloaded successfully
