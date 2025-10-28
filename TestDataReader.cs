using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using CsvHelper;
using ExcelDataReader;

namespace PayliteNG
{
    public static class TestDataReader
    {
        // Read from CSV
        public static IEnumerable<object[]> GetDataFromCsv(string filePath)
        {
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

            foreach (var record in csv.GetRecords<dynamic>())
            {
                var dict = (IDictionary<string, object>)record;
                yield return new object[]
                {
                    dict["Sector"]?.ToString(),
                    dict["Alias"]?.ToString(),
                    dict["Country"]?.ToString()
                };
            }
        }

        // Read from Excel
        public static IEnumerable<object[]> GetDataFromExcel(string filePath)
        {
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
            using var stream = File.Open(filePath, FileMode.Open, FileAccess.Read);
            using var reader = ExcelReaderFactory.CreateReader(stream);
            var dataSet = reader.AsDataSet();

            var table = dataSet.Tables[0];
            for (int i = 1; i < table.Rows.Count; i++) // skip header
            {
                yield return new object[]
                {
                    table.Rows[i][0].ToString(),
                    table.Rows[i][1].ToString(),
                    table.Rows[i][2].ToString()
                };
            }
        }
    }
}