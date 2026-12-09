Feature: Restful Booker - CRUD operations with bookings
  As a hotel administrator
  I want to manage bookings through the Restful Booker Web API
  So that guest reservations are created, read, updated and deleted correctly

  Background:
    Given the Restful Booker API is available

  @smoke
  Scenario: Health check of the service
    When I send a ping request
    Then the response status code should be 201

  # ---------- Authorization ----------

  @auth
  Scenario: Admin receives a token with valid credentials
    When I request a token with username "admin" and password "password123"
    Then the response status code should be 200
    And the auth response should contain a token

  @auth @negative
  Scenario: Token is not issued for invalid credentials
    When I request a token with username "admin" and password "wrong-password"
    Then the response status code should be 200
    And the auth response reason should be "Bad credentials"

  # ---------- Create ----------

  @create
  Scenario Outline: Create a booking
    Given I have a booking for "<firstname>" "<lastname>" costing <price> with deposit paid "<deposit>" from "<checkin>" to "<checkout>" needing "<needs>"
    When I create the booking
    Then the response status code should be 200
    And the response should contain a new booking id
    And the created booking should match the request

    Examples:
      | firstname | lastname   | price | deposit | checkin    | checkout   | needs         |
      | Ivan      | Petrenko   | 150   | true    | 2026-12-10 | 2026-12-15 | Breakfast     |
      | Olena     | Shevchenko | 1     | false   | 2027-01-01 | 2027-01-02 | Late checkout |
      | Taras     | Bondar     | 99999 | true    | 2027-06-01 | 2027-06-30 | Parking       |

  # ---------- Read ----------

  @read
  Scenario: Read an existing booking by id
    Given a booking exists for "Andrii" "Koval"
    When I get the booking by its id
    Then the response status code should be 200
    And the booking first name should be "Andrii"
    And the booking last name should be "Koval"

  @read
  Scenario: The list of bookings contains a created booking
    Given a booking exists for "Mykola" "Lysenko"
    When I get all booking ids
    Then the response status code should be 200
    And the booking id list should contain the created booking

  @read
  Scenario: Search bookings by guest name
    Given a booking exists for a guest with a unique last name
    When I search bookings by the guest's first and last name
    Then the response status code should be 200
    And the booking id list should contain the created booking

  @read @negative
  Scenario: Reading a booking that does not exist
    When I get the booking with id 999999999
    Then the response status code should be 404

  # ---------- Update ----------

  @update
  Scenario: Fully update a booking
    Given a booking exists for "Iryna" "Melnyk"
    And I am authorized as admin
    When I update the booking with:
      | field           | value      |
      | firstname       | Iryna      |
      | lastname        | Tkachenko  |
      | totalprice      | 500        |
      | depositpaid     | false      |
      | checkin         | 2027-02-01 |
      | checkout        | 2027-02-05 |
      | additionalneeds | Dinner     |
    Then the response status code should be 200
    And the booking last name should be "Tkachenko"
    And the booking total price should be 500
    When I get the booking by its id
    Then the response status code should be 200
    And the booking last name should be "Tkachenko"
    And the booking additional needs should be "Dinner"

  @update
  Scenario: Partially update a booking
    Given a booking exists for "Petro" "Savchenko"
    And I am authorized as admin
    When I partially update the booking with first name "Pavlo" and total price 777
    Then the response status code should be 200
    And the booking first name should be "Pavlo"
    And the booking total price should be 777
    And the booking last name should be "Savchenko"

  @update @negative
  Scenario: Update without a token is forbidden
    Given a booking exists for "Yurii" "Moroz"
    When I update the booking last name to "Hacker" without a token
    Then the response status code should be 403
    When I get the booking by its id
    Then the booking last name should be "Moroz"

  # ---------- Delete ----------

  @delete
  Scenario: Delete a booking
    Given a booking exists for "Oksana" "Hrytsenko"
    And I am authorized as admin
    When I delete the booking
    Then the response status code should be 201
    When I get the booking by its id
    Then the response status code should be 404

  @delete @negative
  Scenario: Delete without a token is forbidden
    Given a booking exists for "Serhii" "Kravets"
    When I delete the booking without a token
    Then the response status code should be 403
    When I get the booking by its id
    Then the response status code should be 200

  # ---------- Full lifecycle ----------

  @crud
  Scenario: Full CRUD lifecycle of a booking
    Given I have a booking for "Kateryna" "Ivanenko" costing 300 with deposit paid "true" from "2027-03-01" to "2027-03-07" needing "Breakfast"
    When I create the booking
    Then the response status code should be 200
    And the response should contain a new booking id
    When I get the booking by its id
    Then the response status code should be 200
    And the booking first name should be "Kateryna"
    Given I am authorized as admin
    When I partially update the booking with first name "Katia" and total price 350
    Then the response status code should be 200
    And the booking first name should be "Katia"
    When I delete the booking
    Then the response status code should be 201
    When I get the booking by its id
    Then the response status code should be 404
