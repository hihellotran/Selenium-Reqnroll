using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;
using WebDriverManager.Helpers;

namespace Core.UI
{
    public static class BrowserFactory
    {
        private static IWebDriver? _webDriver;

        public static void InitializeDriver(string browserName)
        {
            if (_webDriver != null) return;

            switch (browserName.ToLower())
            {
                case "chrome":
                    new DriverManager().SetUpDriver(new ChromeConfig(), VersionResolveStrategy.MatchingBrowser);
                    var chromeOptions = new OpenQA.Selenium.Chrome.ChromeOptions();
                    chromeOptions.AddArgument("test-type");
                    chromeOptions.AddArgument("--no-sandbox");

                    _webDriver = new ChromeDriver(chromeOptions);
                    break;

                case "firefox":
                    new DriverManager().SetUpDriver(new FirefoxConfig(), VersionResolveStrategy.MatchingBrowser);
                    var firefoxOptions = new OpenQA.Selenium.Firefox.FirefoxOptions();
                    firefoxOptions.AddArgument("--headless"); 

                    _webDriver = new FirefoxDriver(firefoxOptions);
                    break;

                default:
                    throw new ArgumentException("Not a valid driver");
            }
        }

        public static IWebDriver GetWebDriver()
        {
            if (_webDriver == null)
                throw new Exception("WebDriver is NULL. Did you call InitializeDriver()?");

            return _webDriver;
        }

        public static void CleanUpWebDriver()
        {
            if (_webDriver != null)
            {
                _webDriver.Quit();
                _webDriver.Dispose();
                _webDriver = null; 
            }
        }
    }
}