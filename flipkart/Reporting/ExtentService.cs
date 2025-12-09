
using System.IO;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace Flipkart.Reporting
{
    public static class ExtentService
    {
        private static ExtentReports _extent;
        public static ExtentReports Instance => _extent;

        public static void Start()
        {
            if (_extent != null) return;
            var reportsDir = Path.Combine(Directory.GetCurrentDirectory(), "Reports");
            Directory.CreateDirectory(reportsDir);
            var spark = new ExtentSparkReporter(Path.Combine(reportsDir, "ExtentReport.html"));
            _extent = new ExtentReports();
            _extent.AttachReporter(spark);
        }

        public static void Flush() => _extent?.Flush();
    }
}
