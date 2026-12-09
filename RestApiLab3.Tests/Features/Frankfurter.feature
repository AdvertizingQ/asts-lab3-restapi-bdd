Feature: Frankfurter - currency exchange rates
  As a user of a currency converter
  I want to get official exchange rates from the Frankfurter Web API
  So that conversions are based on correct European Central Bank data

  # Frankfurter (https://frankfurter.dev) - category "Currency Exchange" of public-api-lists.
  # The API is read-only, so only GET requests are tested.
  # Historical rates never change, so exact values can be checked.

  @smoke
  Scenario: List of supported currencies
    When I request the list of currencies
    Then the response status code should be 200
    And the currency "EUR" should be named "Euro"
    And the currency "USD" should be named "United States Dollar"
    And there should be at least 25 currencies

  @negative
  Scenario: Ukrainian hryvnia is not published by the ECB
    When I request the list of currencies
    Then the response status code should be 200
    And the currency "UAH" should not be in the list

  Scenario: Latest rates for euro
    When I request the latest rates from "EUR"
    Then the response status code should be 200
    And the base currency should be "EUR"
    And the amount should be 1
    And the rates should contain "USD"
    And the rates should not contain "EUR"
    And all rates should be positive

  Scenario: Latest rates only for the requested currencies
    When I request the latest rates from "USD" to "EUR,GBP,PLN"
    Then the response status code should be 200
    And the base currency should be "USD"
    And the rates should contain exactly 3 currencies

  @historical
  Scenario Outline: Historical rate on a fixed date
    When I request the rate from "<from>" to "<to>" on "<date>"
    Then the response status code should be 200
    And the rate date should be "<date>"
    And the rate for "<to>" should be <rate>

    Examples:
      | from | to  | date       | rate   |
      | EUR  | USD | 2024-01-02 | 1.0956 |
      | EUR  | USD | 2024-01-05 | 1.0921 |
      | EUR  | USD | 2024-01-08 | 1.0946 |

  @historical
  Scenario: Converting an amount multiplies the rate
    When I convert 10 "EUR" to "USD" on "2024-01-02"
    Then the response status code should be 200
    And the amount should be 10
    And the rate for "USD" should be 10.956

  @historical
  Scenario: On a weekend the rate of the previous working day is returned
    When I request the rate from "EUR" to "USD" on "2024-01-06"
    Then the response status code should be 200
    And the rate date should be "2024-01-05"

  @historical @negative
  Scenario: Unsupported target currency is ignored
    When I request the rate from "EUR" to "USD,UAH" on "2024-01-02"
    Then the response status code should be 200
    And the rates should contain "USD"
    And the rates should not contain "UAH"

  @timeseries
  Scenario: Rates for a period contain only working days
    When I request rates from "EUR" to "USD" from "2024-01-02" to "2024-01-08"
    Then the response status code should be 200
    And the period should start on "2024-01-02"
    And the period should contain 5 days
    And the period should not contain "2024-01-06"
    And the period should not contain "2024-01-07"

  @negative
  Scenario: Unknown base currency is not found
    When I request the latest rates from "XYZ"
    Then the response status code should be 404
