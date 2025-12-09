using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;
using SeleniumExtras.WaitHelpers;

namespace Flipkart.Pages
{
    public class ResultsPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public ResultsPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
        }

        // Find all product links containing /p/

        private By ProductCards => By.XPath("(//div[contains(@class,'_13oc-S')]//a[contains(@href,'/p/')])[1]");


        // private By ProductCards => By.XPath("//a[contains(@href,'/p/')]");
        private By ProductContainer => By.CssSelector("div._1AtVbE, div._75nlfW");

        //public bool HasResults()
        //{
        //    try
        //    {
        //        // Wait for container
        //        _wait.Until(ExpectedConditions.ElementExists(ProductContainer));

        //        // Wait for product cards
        //        return _wait.Until(d => d.FindElements(ProductCards).Any(e => e.Displayed));
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //}

        // Close popups if present
        public void CloseExtraPopupsIfPresent()
        {
            var buttons = _driver.FindElements(By.CssSelector("button._2KpZ6l._2doB4z"));
            foreach (var btn in buttons.Where(b => b.Displayed)) btn.Click();
        }

        //public ProductPage OpenFirstProduct()
        //{
        //    CloseExtraPopupsIfPresent();

        //    // Wait until first product is clickable
        //    var first = _wait.Until(ExpectedConditions.ElementToBeClickable(ProductCards));
        //    first.Click();

        //    // Switch to new tab if product opens in a new window
        //    _driver.SwitchTo().Window(_driver.WindowHandles.Last());
        //    return new ProductPage(_driver);
        //}
    }
}
