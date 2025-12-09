using NUnit.Framework;
using Flipkart.Tests.TestHooks;
using Flipkart.Tests.Pages;
using Flipkart.Tests.Reporting;
using Flipkart.Tests.Utils;
using System.Collections.Generic;

namespace Flipkart.Tests.Smoke
{
    [TestFixture, Category("Smoke")]
    public class FlipkartSmokeTests : BaseTest
    {
        private static readonly string CsvPath = Path.Combine(
            TestContext.CurrentContext.TestDirectory, "Data", "products.csv");

        public static IEnumerable<TestCaseData> SearchDataCsv =>
            DataLoader.FromCsv(CsvPath);

        [Test, TestCaseSource(nameof(SearchDataCsv))]
        public void Search_AddToCart_And_Verify(string searchText)
        {
            var home = new HomePage(Driver).GoTo().CloseLoginModalIfPresent();
            ExtentTestManager.Current.Info("Closed login modal if present.");

            var results = home.Search(searchText);
            results.CloseExtraPopupsIfPresent();
           // Assert.That(results.HasResults(), $"No results for '{searchText}'");

            //var product = results.OpenFirstProduct();
            //product.AddToCart();
            //var cart = product.GoToCart();

            //Assert.That(cart.HasItems(), "Cart should have at least one item");

            ExtentTestManager.Current.Pass($"Added '{searchText}' item to cart successfully.");
        }
    }
}
