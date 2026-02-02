using Assignment.Reports;

namespace Assignment.UI.Commands
{
    public class ViewFinancialReportCommand : IMenuCommand
    {
        private readonly FinancialReportGenerator _generator;

        public ViewFinancialReportCommand(FinancialReportGenerator generator)
        {
            _generator = generator;
        }

        public void Execute()
        {
            var report = _generator.Generate();

            System.Console.WriteLine("\nFinancial Report:");
            foreach (var line in report.Lines)
                System.Console.WriteLine("{0}: Total price of item: {1:C}", line.ItemName, line.TotalCost);

            System.Console.WriteLine("{0}: {1:C}", "Total price of all items", report.GrandTotal);
        }
    }
}
