using NUnit.Framework;
using OpenQA.Selenium;
using Flipkart.Tests.Reporting;
using Flipkart.Tests.Utils;
using System.Threading;

namespace Flipkart.TestHooks
{
    [Parallelizable(ParallelScope.All)]
    public class BaseTest
    {
        private static ThreadLocal<IWebDriver> _driver = new ThreadLocal<IWebDriver>();
        protected IWebDriver Driver => _driver.Value;

        [OneTimeSetUp]
        public void ReportStart() => ExtentService.Start();

        [SetUp]
        public void SetUp()
        {
            _driver.Value = DriverFactory.Create();
            ExtentTestManager.CreateMainTest(TestContext.CurrentContext.Test.Name);
        }

        [TearDown]
        public void TearDown()
        {
            // Take screenshot on failure
            if (TestContext.CurrentContext.Result.Outcome.Status
                == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                string path = ScreenshotHelper.TakeScreenshot(Driver, TestContext.CurrentContext.Test.Name);
                if (!string.IsNullOrEmpty(path))
                    ExtentTestManager.Current.AddScreenCaptureFromPath(path);
            }

            Driver?.Quit();

            if (_driver != null)
            {
                _driver.Dispose();
                _driver = new ThreadLocal<IWebDriver>();
            }
        }

        [OneTimeTearDown]
        public void ReportFlush()
        {
            ExtentService.Flush();
            _driver?.Dispose();
        }
    }
}
