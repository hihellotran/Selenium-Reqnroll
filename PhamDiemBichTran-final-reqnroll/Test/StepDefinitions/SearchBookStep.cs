using NUnit.Framework;
using Reqnroll;
using Test.Pages;
using Services.Model.UI;
using Test.Pages.Components;

namespace Test.StepDefinitions
{
    [Binding]
    public class SearchBookSteps
    {
        private readonly NavbarComponent navbarComponent;
        private readonly BookStorePage searchBookPage;

        public SearchBookSteps(NavbarComponent navbarComponent, BookStorePage searchBookPage)
        {
            this.navbarComponent = navbarComponent;
            this.searchBookPage = searchBookPage;
        }

        [Given("the user is on the Book Store page")]
        public void GivenTheUserIsOnTheBookStorePage()
        {
            navbarComponent.NavigateToBooksMenu();
        }

        [When(@"the user searches for book")]
        public void WhenTheUserSearchesForBook(DataTable table)
        {
            var book = table.CreateInstance<Book>(); 
            searchBookPage.SearchBook(book);
        }

        [Then(@"all displayed books should contain")]
        public void ThenAllDisplayedBooksShouldContain(DataTable table)
        {
            var book = table.CreateInstance<Book>(); 

            var result = searchBookPage.AreAllBooksMatched(book);

            Assert.That(result, Is.True, $"Not all books contain the searched book title: {book.BookTitle}");
        }
    }
}