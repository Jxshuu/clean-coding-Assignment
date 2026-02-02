using Assignment.UseCases;
using Assignment.UI;

namespace Assignment.UI.Commands
{
    public class AddQuantityCommand : IMenuCommand
    {
        private readonly IUserIO _io;
        private readonly StationeryService _service;

        public AddQuantityCommand(IUserIO io, StationeryService service)
        {
            _io = io;
            _service = service;
        }

        public void Execute()
        {
            string employeeName = _io.ReadString("\nEmployee Name");
            int itemId = _io.ReadInt("Item ID");
            int qtyToAdd = _io.ReadInt("How many items would you like to add?");
            double price = _io.ReadDouble("Item Price");

            var result = _service.AddQuantityToItem(employeeName, itemId, qtyToAdd, price);

            if (!result.Success)
            {
                _io.WriteLine(result.Error);
                return;
            }

            _io.WriteLine("Quantity added.");
        }
    }
}
