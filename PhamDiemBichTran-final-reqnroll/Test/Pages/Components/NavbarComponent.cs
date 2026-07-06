using System.Runtime.ConstrainedExecution;
using OpenQA.Selenium;
using Core.UI;
namespace Test.Pages.Components
{
    public class NavbarComponent
    {
        private WebObject _loginButton = new WebObject(By.Id("login"), "Login Button");
        private WebObject _booksStoreApplication = new WebObject(By.XPath("//h5[text()='Book Store Application']"), "Books STore Application");
        private WebObject _profileMenu = new WebObject(By.XPath("//span[text()='Profile']"), "Profile Menu");
        private WebObject _bookStore = new WebObject(By.XPath("//span[text()='Book Store']"), "Book Store Menu");
        private WebObject _bookStoreButton = new WebObject(By.Id("gotoStore"), "Book Store Button");
        private WebObject _forms = new WebObject(By.XPath("//h5[text()='Forms']"), "Forms Menu");
        private WebObject _registerMenu = new WebObject(By.XPath("//a[@href='/automation-practice-form']"), "Register Menu");


        public void NavigateToLoginPage()
        {
            _loginButton.ClickOnElement();
        }
        public void NavigateToBooksMenu()
        {
            _booksStoreApplication.ClickOnElement();
        }
        public void NavigateToBookStore()
        {
            _bookStoreButton.ClickOnElement();
        }
        public void NavigateToRegister()
        {
            _forms.ClickOnElement();
            _registerMenu.ClickOnElement();
        }

        public bool IsAtProfilePage()
        {
        return _profileMenu.IsElementDisplayed();
        }
    }
}


