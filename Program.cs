
namespace FluentBuilderPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             DbContextOptionsBuilder – for configuring Entity Framework
             WebApplicationBuilder – in ASP.NET Core setup
             StringBuilder – fluent string construction
             LoggerFactory – for structured logging config
             ConfigurationBuilder – for reading appsettings.json and environment variables
             */
            var report = ReportBuilder.Empty()
                         .WithTitle("Satış Raporu")
                         .AddHeaders("Ürün", "Bölge", "Revenue")
                         .AddRow("Laptop", "US", "100")
                         .AddRow("Araba", "20")
                         .WithFooter("Generated on 2026-01-07")
                         .WithFooter($"Generated on {DateTime.UtcNow}")
                         .ExportAs(ReportFormat.Excel)
                         .Build();

            report.Generate();


            Console.ReadLine();
        }
    }
}
