Feature: Login

  Scenario: Login required
    When I open the homepage
    Then I should be redirected to the login page

  Scenario: User logs in as Bob
    When I open the homepage
    Then I should be redirected to the login page
    And when I enter the username 'bob' and password 'bob'
    And I click the login button
    Then I should be redirected back to the application