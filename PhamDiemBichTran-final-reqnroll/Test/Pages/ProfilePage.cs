using OpenQA.Selenium;
using Core.UI;
using Services.Model.API;

namespace Test.Pages
{
    public class ProfilePage
    {
        private readonly WebObject _searchInput =new WebObject(By.Id("searchBox"), "Search Input");

        private readonly WebObject _bookTitles = new WebObject(By.XPath("//span[starts-with(@id,'see-book-')]/a"), "Book Titles");

        private readonly WebObject _confirmDeleteButton = new WebObject(By.Id("closeSmallModal-ok"), "Confirm Delete Button");

        private readonly WebObject _deletebutton = new WebObject(By.XPath("//span[@title='Delete']"), "Delete Button");


        private WebObject DeleteButton(string bookTitle)
        {
            return new WebObject(
                By.XPath($"//a[text()='{bookTitle}']/ancestor::tr//span[@title='Delete']"),
                $"Delete Button: {bookTitle}");
        }

        private WebObject BookRow(string bookTitle)
        {
            return new WebObject(
                By.XPath($"//a[text()='{bookTitle}']/ancestor::tr"),
                $"Book Row: {bookTitle}");
        }

        public void SearchBook(string bookTitle)
        {
            _searchInput.SendKeys(bookTitle);
        }

        public bool AreAllBooksMatched(string bookTitle)
        {
            var titles = _bookTitles.GetElementsText();

            return titles.All(title =>
                title.Contains(bookTitle, StringComparison.OrdinalIgnoreCase));
        }

        public void DeleteBook(string bookTitle)
        {
            DeleteButton(bookTitle).ClickOnElement();
        }

        public void DeleteBook()
        {
            _deletebutton.ClickOnElement();
        }

        public void ClickOk()
        {
            _confirmDeleteButton.ClickOnElement();
        }

        public void ConfirmAlert()
        {
            WebObjectExtension.AcceptAlertIfPresent();
        }

        public bool IsBookDeleted(string bookTitle)
        {
            return !BookRow(bookTitle).IsElementPresent();
        }
    }
}