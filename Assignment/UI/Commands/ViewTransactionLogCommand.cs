using Assignment.Persistence;

namespace Assignment.UI.Commands
{
    public class ViewTransactionLogCommand : IMenuCommand
    {
        private readonly ITransactionLogStore _log;

        public ViewTransactionLogCommand(ITransactionLogStore log)
        {
            _log = log;
        }

        public void Execute()
        {
            var tls = _log.GetTransactionLog();

            System.Console.WriteLine("\nTransaction Log:");
            System.Console.WriteLine(
                "\t{0, -20} {1, -16} {2, -6} {3, -12} {4, -10} {5, -12} {6, -12}",
                "Date", "Type", "ID", "Name", "Quantity", "Employee", "Price");

            foreach (var entry in tls)
            {
                System.Console.WriteLine(
                    "\t{0, -20} {1, -16} {2, -6} {3, -12} {4, -10} {5, -12} {6, -12}",
                    entry.DateAdded.ToString("dd/MM/yyyy"),
                    entry.TypeOfTransaction,
                    entry.ItemID,
                    entry.ItemName,
                    entry.Quantity,
                    entry.EmployeeName,
                    entry.TypeOfTransaction.Equals("Quantity Removed") ? "" : string.Format("{0:C}", entry.ItemPrice));
            }
        }
    }
}
