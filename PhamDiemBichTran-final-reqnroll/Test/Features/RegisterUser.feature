@register
Feature: Student Registration

Scenario Outline: Register a student information
  Given the user is on Student Registration Form page
  When the user inputs student information:
    | Field      | Value          |
    | FirstName  | <FirstName>    |
    | LastName   | <LastName>     |
    | Email      | <Email>        |
    | Gender     | <Gender>       |
    | Mobile     | <Mobile>       |
    | BirthDay   | <BirthDay>     |
    | BirthMonth | <BirthMonth>   |
    | BirthYear  | <BirthYear>    |
    | Subject    | <Subject>      |
    | Hobbies    | <Hobbies>      |
    | Picture    | <Picture>      |
    | Address    | <Address>      |
    | State      | <State>        |
    | City       | <City>         |
  And the user clicks on Submit button
  Then an successfully message "Thanks for submitting the form" is shown
  And all information of student form is shown

Examples:
| FirstName | LastName | Email                | Gender | Mobile     | BirthDay | BirthMonth | BirthYear | Subject | Hobbies      | Picture                                                | Address              | State | City  |
| Bich      | Tran     | bichtran@example.com | Female | 1234567890 | 22       | May        | 2024      | Maths   | Sports,Music | Resources\UiData\Screenshot 2026-05-27 150336.png | 123 Ho Chi Minh City | NCR   | Delhi |