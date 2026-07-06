using Services.API;
using Services.Model.API;
using Test.Pages;
using Test.Pages.Components;
using Core.Utilities;

namespace Test.StepDefinitions;

[Binding]
public class DeleteBookSteps
{
    private readonly BookStorePage _bookStorePage;
    private readonly LoginPage _loginPage;
    private readonly NavbarComponent _navbarComponent;

    private readonly BookStoreService _bookStoreService;
    private readonly AccountService _accountService;
    private readonly ProfilePage _profilePage;

    private const string UserDataPath = "Resources/ApiData/UserData.json";
    private const string BookDataPath = "Resources/ApiData/BookData.json";


    private BookApi _book = null!;

    public DeleteBookSteps(
        BookStorePage bookStorePage,
        LoginPage loginPage,
        NavbarComponent navbarComponent,
        BookStoreService bookStoreService,
        AccountService accountService, ProfilePage profilePage)
    {
        _bookStorePage = bookStorePage;
        _loginPage = loginPage;
        _navbarComponent = navbarComponent;
        _bookStoreService = bookStoreService;
        _accountService = accountService;
        _profilePage = profilePage;
    }

    [Given(@"there is a book named ""(.*)""")]
    public async Task GivenThereIsABookNamed(string bookTitle)
    {
        var user = JsonHelper.ReadFromJsonFile<UserApi>(UserDataPath);

        var books = JsonHelper.ReadFromJsonFile<List<BookApi>>(BookDataPath);

        _book = books.First(x => x.BookTitle.Equals(bookTitle, StringComparison.OrdinalIgnoreCase));

        string token = await _accountService.GenerateToken(user);

        await _bookStoreService.AddBook(user.UserId, token, _book.Isbn);
    }

    [Given(@"the user logs into the application")]
    public void GivenTheUserLogsIntoTheApplication()
    {
        var user = JsonHelper.ReadFromJsonFile<UserApi>(UserDataPath);

        _navbarComponent.NavigateToBooksMenu();
        _navbarComponent.NavigateToLoginPage();

        _loginPage.Login(user);
    }

    [Given(@"the user is on the Profile page")]
    public void GivenTheUserIsOnTheProfilePage()
    {
        Assert.That(_navbarComponent.IsAtProfilePage(), Is.True);
    }

    [When(@"the user search book ""(.*)""")]
    public void WhenTheUserSearchBook(string bookTitle)
    {

        _profilePage.SearchBook(bookTitle);
    }

    [When(@"the user clicks on Delete icon")]
    public void WhenTheUserClicksOnDeleteIcon()
    {
        _profilePage.DeleteBook();
    }

    [When(@"the user clicks on OK button")]
    public void WhenTheUserClicksOnOKButton()
    {
        _profilePage.ClickOk();
    }

    [When(@"the user clicks on OK button of alert ""(.*)""")]
    public void WhenTheUserClicksOnOKButtonOfAlert(string message)
    {
        _profilePage.ConfirmAlert();
    }

    [Then(@"the book is not shown")]
    public void ThenTheBookIsNotShown()
    {
        Assert.That(_profilePage.IsBookDeleted(_book.BookTitle),Is.True, $"Book '{_book.BookTitle}' still exists.");
    }
}