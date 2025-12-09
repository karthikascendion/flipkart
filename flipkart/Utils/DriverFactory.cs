using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Chrome;

namespace Flipkart.TestHooks
{
    public static class DriverFactory
    {
        public static IWebDriver Create()
        {
            // Example: use Edge
            var options = new EdgeOptions();
            options.AddArgument("start-maximized");
            return new EdgeDriver(options);
        }
    }
}
