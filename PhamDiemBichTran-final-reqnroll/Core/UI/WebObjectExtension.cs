using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Core.UI
{
    public static class WebObjectExtension
    {
    public static WebDriverWait Wait
    {
        get
        {
           
            var webDriverWait = new WebDriverWait(
                BrowserFactory.GetWebDriver(),
                TimeSpan.FromSeconds(30));

            webDriverWait.IgnoreExceptionTypes(
                typeof(StaleElementReferenceException), 
                typeof(NoSuchElementException)
            );

            return webDriverWait;
        }
    }

        public static IWebElement WaitForElementToBeVisible(this WebObject webObject)
        {
            Wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));

            return Wait.Until(driver =>
            {
                var element = driver.FindElement(webObject.By);
                return element.Displayed ? element : null;
            });
        }

        public static IWebElement WebElement(this WebObject webObject)
            => webObject.WaitForElementToBeVisible();

        public static bool IsElementDisplayed(this WebObject webObject)
        {
            try
            {
                webObject.WaitForElementToBeVisible();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static void ClickOnElement(this WebObject webObject)
        {
            var driver = BrowserFactory.GetWebDriver();
            var element = webObject.WaitForElementToBeVisible();

            webObject.ScrollIntoView();

            try
            {
                element.Click();
            }
            catch (ElementClickInterceptedException)
            {

                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
            }
        }

        public static void SendKeys(this WebObject webObject, string text)
        {
            var element = webObject.WaitForElementToBeVisible();
            webObject.ScrollIntoView();

            element.Clear();
            element.SendKeys(text);
            
        }

        public static bool IsElementPresent(this WebObject webObject)
        {
            return BrowserFactory.GetWebDriver().FindElements(webObject.By).Any();
        }

        public static void AcceptAlertIfPresent()
        {
            try
            {
                Wait.Until(driver =>
                {
                    try
                    {
                        return driver.SwitchTo().Alert() != null;
                    }
                    catch
                    {
                        return false;
                    }
                });

                BrowserFactory.GetWebDriver().SwitchTo().Alert().Accept();
            }
            catch
            {
                // Ignore if no alert appears
            }
        }

    public static WebObject ScrollIntoView(this WebObject webObject)
        {
            var driver = BrowserFactory.GetWebDriver();
            
            var element = webObject.WaitForElementToBeVisible(); 

            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].scrollIntoView({behavior: 'smooth', block: 'center'});", element);

            return webObject;
        }

        public static void SelectCustomDropdown(this WebObject webObject, string value)
        {
            webObject.SendKeys(value);

            var option = new WebObject(By.XPath($"//div[text()='{value}']"),$"{value} Option");

            if (!option.IsElementDisplayed())
                throw new NoSuchElementException($"Option not found: {value}");

            option.ClickOnElement();
        }

        public static void SelectByText(this WebObject webObject, string text)
        {
            new SelectElement(webObject.WaitForElementToBeVisible()).SelectByText(text);
        }

        public static List<string> GetElementsText(this WebObject webObject)
        {
            var driver = BrowserFactory.GetWebDriver();

            Wait.Until(d => d.FindElements(webObject.By).Count > 0);

            return driver.FindElements(webObject.By).Select(e => e.Text.Trim()) .ToList();
        }

        public static bool ContainsText(this WebObject webObject, string expectedText)
        {
            try
            {
                return webObject.WaitForElementToBeVisible().Text.Trim().Contains(expectedText,StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }
        public static bool WaitForElementToDisappear(this WebObject webObject)
        {
            try
            {
                Wait.Until(_ =>
                    !BrowserFactory.GetWebDriver()
                        .FindElements(webObject.By)
                        .Any());

                return true;
            }
            catch
            {
                return false;
            }
        }

        public static void WaitForSearchResult(this WebObject webObject, string expectedText)
    {
        Wait.Until(_ =>
    {
        var texts = webObject.GetElementsText();

        return texts.Count == 1 &&
               texts[0].Equals(
                   expectedText,
                   StringComparison.OrdinalIgnoreCase);
    });
    }

    }
}