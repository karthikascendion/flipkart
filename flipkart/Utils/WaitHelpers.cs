
using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Flipkart.Utils
{
    public static class WaitHelpers
    {
        public static IWebElement WaitClickable(IWebDriver driver, By by, int seconds = 10)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(seconds));
            return wait.Until(d =>
            {
                var el = d.FindElement(by);
                return (el.Displayed && el.Enabled) ? el : null;
            });
        }

        public static void WaitForPageReady(IWebDriver driver, int seconds = 15)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(seconds));
            wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState").Equals("complete"));
        }
    }
}
