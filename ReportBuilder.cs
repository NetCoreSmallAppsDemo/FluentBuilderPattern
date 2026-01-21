using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace FluentBuilderPattern
{
    public sealed class ReportBuilder
    {
        private string _title = string.Empty;
        private List<string> _headers = new List<string>();

        private List<List<string>> _rows
            = new List<List<string>>();


        private string _footer = string.Empty;
        private ReportFormat _reportFormat = ReportFormat.Pdf;

        public ReportBuilder() { 
        
        }

        public static ReportBuilder Empty() => new();

        public ReportBuilder WithTitle(string title)
        {
            _title = title ?? "Untitled Report";
            return this;
        }

        public ReportBuilder AddHeaders(params string[] headers)
        {
            _headers.AddRange(headers);
            return this;
        }

        public ReportBuilder AddRow(params string[] row)
        {
            _rows.Add(row.ToList());
            return this;
        }

        public ReportBuilder WithFooter(string footer)
        {
            _footer = footer ?? $"Generated on {DateTime.UtcNow}";
            return this;
        }


        public ReportBuilder ExportAs(ReportFormat reportFormat)
        {
            _reportFormat = reportFormat;
            return this;
        }

        public Report Build()
        {
            return new Report()
            {
                Title = _title,
                Headers = _headers,
                Rows = _rows,
                Footer = _footer,
                Format = _reportFormat
            };
        }


    }
}
