using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment.Reports
{
    public class FinancialReport
    {
        public List<FinancialReportLine> Lines { get; } = new List<FinancialReportLine>();
        public double GrandTotal { get; set; }
    }

    public class FinancialReportLine
    {
        public string ItemName { get; set; }
        public double TotalCost { get; set; }
    }
}