using System.IO;
using System.Text.RegularExpressions;
using OpenQA.Selenium;

namespace Flipkart.Utils
{
    public static class ScreenshotHelper
    {
        public static string TakeScreenshot(IWebDriver driver, string testName)
        {
            if (driver == null) return null;

            var dir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "Screenshots");
            Directory.CreateDirectory(dir);

            string safeName = Regex.Replace(testName, @"[<>:""/\\|?*]", "_");

            var fileName = $"{safeName}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
            var path = Path.Combine(dir, fileName);

            var screenshot = ((ITakesScreenshot)driver).GetScreenshot();
            screenshot.SaveAsFile(path); // PNG by default

            return path;
        }
    }
}
