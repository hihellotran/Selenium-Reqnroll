using NUnit.Framework;
using Reqnroll;
using Services.Model.UI;
using Test.Pages;
using Test.Pages.Components;

namespace Test.StepDefinitions;

[Binding]
public class StudentRegistrationSteps
{
    private readonly RegisterPage registerPage;
    private readonly NavbarComponent navbarComponent;

    private RegisterUser _registerUser;

    public StudentRegistrationSteps(RegisterPage registerPage, NavbarComponent navbarComponent)
    {
        this.registerPage = registerPage;
        this.navbarComponent = navbarComponent;
    }

    [Given(@"the user is on Student Registration Form page")]
    public void GivenTheUserIsOnStudentRegistrationFormPage()
    {
        navbarComponent.NavigateToRegister();
    }

    [When(@"the user inputs student information:")]
    public void WhenTheUserInputsStudentInformation(Table table)
    {
        Dictionary<string, string> data = table.Rows.ToDictionary(
            row => row["Field"],
            row => row["Value"]);

        _registerUser = new RegisterUser
        {
            FirstName = data["FirstName"],
            LastName = data["LastName"],
            Email = data["Email"],
            Gender = data["Gender"],
            Mobile = data["Mobile"],

            BirthDay = data["BirthDay"],
            BirthMonth = data["BirthMonth"],
            BirthYear = data["BirthYear"],

            Subject = data["Subject"].Split(',').Select(x => x.Trim()).ToList(),

            Hobbies = data["Hobbies"].Split(',').Select(x => x.Trim()).ToList(),

            Picture = data["Picture"],
            Address = data["Address"],
            State = data["State"],
            City = data["City"]
        };

        registerPage.RegisterUser(_registerUser);
    }

    [When(@"the user clicks on Submit button")]
    public void WhenTheUserClicksOnSubmitButton()
    {
        registerPage.ClickSubmit();
    }

    [Then(@"an successfully message ""(.*)"" is shown")]
    public void ThenAnSuccessfullyMessageIsShown(string expectedMessage)
    {
        Assert.That(registerPage.IsMessageDisplayed(expectedMessage),Is.True, $"Expected message '{expectedMessage}' was not displayed.");
    }

    [Then(@"all information of student form is shown")]
    public void ThenAllInformationOfStudentFormIsShown()
    {
        Dictionary<string, string> actualData = registerPage.GetSubmittedData();

        Assert.Multiple(() =>
        {
            Assert.That(actualData["Student Name"],
                Is.EqualTo($"{_registerUser.FirstName} {_registerUser.LastName}"));

            Assert.That(actualData["Student Email"],
                Is.EqualTo(_registerUser.Email));

            Assert.That(actualData["Gender"],
                Does.Contain(_registerUser.Gender));

            Assert.That(actualData["Mobile"],
                Is.EqualTo(_registerUser.Mobile));

            Assert.That(actualData["Address"],
                Is.EqualTo(_registerUser.Address));

            Assert.That(actualData["State and City"],
                Does.Contain(_registerUser.State));

            Assert.That(actualData["State and City"],
                Does.Contain(_registerUser.City));
        });
    }
}