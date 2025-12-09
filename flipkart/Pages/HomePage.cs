using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using SeleniumExtras.WaitHelpers;

namespace Flipkart.Pages
{
    public class HomePage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public HomePage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
        }

        private By LoginModalClose => By.CssSelector("button._2KpZ6l._2doB4z");
        private By SearchBox => By.Name("q");
        private readonly By[] ResultsContainers =
       {
            By.CssSelector("div._1YokD2"),
            By.CssSelector("div._75nlfW"),
            By.CssSelector("div._1AtVbE"),
            By.XPath("//span[contains(text(),'Showing') or contains(text(),'results')]"),
            By.XPath("//div[contains(@class,'_10UF8M')]")
        };

        public HomePage GoTo()
        {
            _driver.Navigate().GoToUrl("https://www.flipkart.com/");
            return this;
        }

        public HomePage CloseLoginModalIfPresent()
        {
            if (_driver.FindElements(LoginModalClose).Count > 0)
                _driver.FindElement(LoginModalClose).Click();
            return this;
        }

        public ResultsPage Search(string text)
        {
            var searchInput = _wait.Until(ExpectedConditions.ElementIsVisible(SearchBox));
            searchInput.Clear();
            searchInput.SendKeys(text);
            searchInput.SendKeys(Keys.Enter);

            // Wait for search results container
            _wait.Until(d =>
               d.PageSource.Contains("Showing") ||
               d.FindElements(By.XPath("//a[contains(@href,'/p/')]")).Count > 0);


            return new ResultsPage(_driver);
        }

        private void WaitForAnyResultsContainer()
        {
            foreach (var locator in ResultsContainers)
            {
                try
                {
                    _wait.Until(ExpectedConditions.ElementExists(locator));
                    return;
                }
                catch { /* try next */ }
            }

            throw new WebDriverTimeoutException("No results container found.");
        }
    }
}

