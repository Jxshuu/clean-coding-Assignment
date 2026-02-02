using Assignment.UseCases;
using Assignment.UI;

namespace Assignment.UI.Commands
{
    public class TakeQuantityCommand : IMenuCommand
    {
        private readonly IUserIO _io;
        private readonly StationeryService _service;

        public TakeQuantityCommand(IUserIO io, StationeryService service)
        {
            _io = io;
            _service = service;
        }

        public void Execute()
        {
            string employeeName = _io.ReadString("\nEmployee Name");
            int itemId = _io.ReadInt("Item ID");
            int qtyToRemove = _io.ReadInt("How many items would you like to remove?");

            var result = _service.TakeQuantityFromItem(employeeName, itemId, qtyToRemove);

            if (!result.Success)
            {
                _io.WriteLine(result.Error);
                return;
            }

            _io.WriteLine("Quantity removed.");
        }
    }
}
