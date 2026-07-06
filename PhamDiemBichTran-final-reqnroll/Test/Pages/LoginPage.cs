using OpenQA.Selenium;
using Core.UI;
using Services.Model.UI;
using Services.Model.API;
namespace Test.Pages
{
    public class LoginPage
    {
        private WebObject _usernameInput = new WebObject(By.Id("userName"), "Username Input");
        private WebObject _passwordInput = new WebObject(By.Id("password"), "Password Input");
        private WebObject _loginButton = new WebObject(By.Id("login"), "Login Button");

        public void FillUsername(string username)
        {
            _usernameInput.SendKeys(username);
        }
        public void FillPassword(string password)
        {
            _passwordInput.SendKeys(password);

        }
        public void ClickLoginButton()
        {
            _loginButton.ClickOnElement();

        }
        public void Login(UserApi user)
        {
            FillUsername(user.UserName);
            FillPassword(user.Password);
            ClickLoginButton();
        }
    }
}