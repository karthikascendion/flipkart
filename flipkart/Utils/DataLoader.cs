using System.Collections.Generic;
using System.Globalization;
using System.IO;
using CsvHelper;
using CsvHelper.Configuration;
using NUnit.Framework;

namespace Flipkart.Utils
{
    public static class DataLoader
    {
        public static IEnumerable<TestCaseData> FromCsv(string path)
        {
            using var reader = new StreamReader(path);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                PrepareHeaderForMatch = args => args.Header.Trim().ToLower()
            });

            csv.Read();
            csv.ReadHeader();

            while (csv.Read())
            {
                string search = csv.GetField<string>("search");
                yield return new TestCaseData(search);
            }
        }
    }
}
