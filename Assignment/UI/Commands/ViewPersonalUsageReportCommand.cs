using Assignment.Persistence;
using Assignment.UI;

namespace Assignment.UI.Commands
{
    public class ViewPersonalUsageReportCommand : IMenuCommand
    {
        private readonly IUserIO _io;
        private readonly ITransactionLogStore _log;

        public ViewPersonalUsageReportCommand(IUserIO io, ITransactionLogStore log)
        {
            _io = io;
            _log = log;
        }

        public void Execute()
        {
            string employeeName = _io.ReadString("Employee name");

            System.Console.WriteLine("\nPersonal Usage Report for {0}", employeeName);
            System.Console.WriteLine("\t{0, -20} {1, -10} {2, -12} {3, -12}",
                "Date Taken", "ID", "Name", "Quantity Removed");

            foreach (var entry in _log.GetTransactionLog())
            {
                if (entry.TypeOfTransaction == "Quantity Removed" && entry.EmployeeName == employeeName)
                {
                    System.Console.WriteLine("\t{0, -20} {1, -10} {2, -12} {3, -12}",
                        entry.DateAdded.ToString("dd/MM/yyyy"),
                        entry.ItemID,
                        entry.ItemName,
                        entry.Quantity);
                }
            }
        }
    }
}
