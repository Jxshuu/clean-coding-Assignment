using Assignment.UseCases;
using Assignment.UI;

namespace Assignment.UI.Commands
{
    public class AddItemCommand : IMenuCommand
    {
        private readonly IUserIO _io;
        private readonly StationeryService _service;

        public AddItemCommand(IUserIO io, StationeryService service)
        {
            _io = io;
            _service = service;
        }

        public void Execute()
        {
            string employeeName = _io.ReadString("\nEmployee Name");
            int itemId = _io.ReadInt("Item ID");
            string itemName = _io.ReadString("Item Name");
            int qty = _io.ReadInt("Item Quantity");
            double price = _io.ReadDouble("Item Price");

            var result = _service.AddItemToStock(employeeName, itemId, itemName, qty, price);

            if (!result.Success)
            {
                _io.WriteLine(result.Error);
                return;
            }

            _io.WriteLine("Item Added");
        }
    }
}
