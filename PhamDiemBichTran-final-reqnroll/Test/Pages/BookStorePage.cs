using OpenQA.Selenium;
using Core.UI;
using Services.Model.UI;

namespace Test.Pages
{
    public class BookStorePage
    {

        private readonly WebObject _searchInput =new WebObject(By.Id("searchBox"), "Search Input");

        private readonly WebObject _bookTitles = new WebObject(By.XPath("//span[starts-with(@id,'see-book-')]/a"), "Book Titles");

        private readonly WebObject _confirmDeleteButton = new WebObject(By.Id("closeSmallModal-ok"), "Confirm Delete Button");


        private WebObject BookRow(string bookTitle)
        {
            return new WebObject( By.XPath($"//span[text()=\"{bookTitle}\"]/ancestor::tr"),
                $"Book Row: {bookTitle}");
        }

        public void SearchBook(string bookTitle)
        {
            _searchInput.SendKeys(bookTitle);
        }

        public void SearchBook(Book book)
        {
            _searchInput.SendKeys(book.BookTitle);
        }

        public bool AreAllBooksMatched(Book book)
        {
            var titles = _bookTitles.GetElementsText();

            return titles.All(title => title.Contains(book.BookTitle, StringComparison.OrdinalIgnoreCase));
        }

    }
}