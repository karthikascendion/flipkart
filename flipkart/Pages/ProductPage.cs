using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using SeleniumExtras.WaitHelpers;

namespace Flipkart.Pages
{
    public class ProductPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public ProductPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
        }

        private By AddToCartButton => By.XPath(
     "//button[contains(text(),'Add to cart') or //span[text()='Add to cart']]"
 );


        public ProductPage AddToCart()
        {
            var btn = _wait.Until(ExpectedConditions.ElementToBeClickable(AddToCartButton));
            btn.Click();
            return this;
        }

        public CartPage GoToCart()
        {
            _driver.Navigate().GoToUrl("https://www.flipkart.com/viewcart?exploreMode=true");
            return new CartPage(_driver);
        }
    }
}
