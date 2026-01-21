using System;
using System.Collections.Generic;
using System.Text;

namespace FluentBuilderPattern
{
    public sealed class Report
    {
        public string Title { get; init; }
        public List<string> Headers { get; init; }

        public List<List<string>> Rows { get; init; }
        public string Footer { get; set; }

        public ReportFormat Format { get; set; }

        public void Generate()
        {
            Console.WriteLine($"Generating {Format} report....");
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Headers : {string.Join(", ", Headers)}");

            foreach (var row in Rows) {
                Console.WriteLine(string.Join(" | ", row));
            }

            Console.WriteLine($"Footer : {Footer}");
        }

    }
}
