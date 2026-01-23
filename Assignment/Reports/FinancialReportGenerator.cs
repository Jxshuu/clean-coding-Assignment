using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment.Reports
{
    public class FinancialReportGenerator
    {
        private readonly TransactionLogManager _log;

        public FinancialReportGenerator(TransactionLogManager log)
        {
            _log = log;
        }

        public FinancialReport Generate()
        {
            // aggregate by item name (or ID if you prefer)
            var totals = new Dictionary<string, double>();
            double grandTotal = 0;

            foreach (var entry in _log.GetTransactionLog())
            {
                if (entry.TypeOfTransaction == "Item Added" || entry.TypeOfTransaction == "Quantity Added")
                {
                    double cost = entry.ItemPrice * entry.Quantity;
                    grandTotal += cost;

                    if (!totals.ContainsKey(entry.ItemName))
                        totals[entry.ItemName] = 0;

                    totals[entry.ItemName] += cost;
                }
            }

            var report = new FinancialReport { GrandTotal = grandTotal };

            foreach (var kvp in totals)
            {
                report.Lines.Add(new FinancialReportLine
                {
                    ItemName = kvp.Key,
                    TotalCost = kvp.Value
                });
            }

            return report;
        }
    }
}