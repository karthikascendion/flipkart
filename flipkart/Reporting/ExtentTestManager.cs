
using AventStack.ExtentReports;

namespace Flipkart.Reporting
{
    public static class ExtentTestManager
    {
        [System.ThreadStatic] private static ExtentTest _mainTest;

        public static ExtentTest CreateMainTest(string name, string desc = null)
        {
            _mainTest = ExtentService.Instance.CreateTest(name, desc);
            return _mainTest;
        }

        public static ExtentTest Current => _mainTest;
    }
}
