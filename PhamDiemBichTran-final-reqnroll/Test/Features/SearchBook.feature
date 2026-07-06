@search
Feature: Book Search

  Scenario Outline: User searches book by book name and verifies results
    Given the user is on the Book Store page
    When the user searches for book
      | BookTitle   |
      | <book name> |
    Then all displayed books should contain
      | BookTitle   |
      | <book name> |

  Examples:
    | book name |
    | Design    |
    | design    |