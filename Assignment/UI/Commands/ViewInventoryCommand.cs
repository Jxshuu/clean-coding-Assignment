using Assignment.Persistence;
using Assignment.UI;

namespace Assignment.UI.Commands
{
    public class ViewInventoryCommand : IMenuCommand
    {
        private readonly IUserIO _io;
        private readonly IStockStore _stock;

        public ViewInventoryCommand(IUserIO io, IStockStore stock)
        {
            _io = io;
            _stock = stock;
        }

        public void Execute()
        {
            System.Console.WriteLine("\nAll items");
            System.Console.WriteLine("\t{0, -4} {1, -20} {2, -20}", "ID", "Name", "Quantity");

            foreach (var i in _stock.GetItems())
            {
                System.Console.WriteLine("\t{0, -4} {1, -20} {2, -20}", i.ID, i.Name, i.Quantity);
            }
        }
    }
}
