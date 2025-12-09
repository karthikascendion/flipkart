using OpenQA.Selenium;
using System.Linq;

namespace Flipkart.Pages
{
    public class CartPage
    {
        private readonly IWebDriver _driver;
        public CartPage(IWebDriver driver) => _driver = driver;

        private By CartItems => By.XPath("//div[contains(@class,'_1AtVbE')]//div[contains(@class,'_2nQkPF')]");



        public bool HasItems() => _driver.FindElements(CartItems).Count > 0;
    }
}
