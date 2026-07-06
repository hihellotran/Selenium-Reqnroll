@delete
Feature: Delete Book

Scenario Outline: Delete book successfully
Given there is a book named "<BookTitle>"
And the user logs into the application
And the user is on the Profile page
When the user search book "<BookTitle>"
And the user clicks on Delete icon
And the user clicks on OK button
And the user clicks on OK button of alert "Book deleted."
Then the book is not shown

Examples:
| BookTitle       |
| Git Pocket Guide|
