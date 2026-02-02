using System;
using Assignment.Persistence;

namespace Assignment.UseCases.Operations
{
    public class AddItemOperation : StockOperationTemplate
    {
        private readonly string _employeeName;
        private readonly int _itemId;
        private readonly string _itemName;
        private readonly int _quantity;
        private readonly double _price;

        private Item _createdItem;

        public AddItemOperation(IEmployeeStore employees, IStockStore stock, ITransactionLogStore log,
            string employeeName, int itemId, string itemName, int quantity, double price)
            : base(employees, stock, log)
        {
            _employeeName = employeeName;
            _itemId = itemId;
            _itemName = itemName;
            _quantity = quantity;
            _price = price;
        }

        protected override OperationResult Validate()
        {
            if (Employees.FindEmployee(_employeeName) == null)
                return OperationResult.Fail("ERROR: Employee not found");

            if (_price < 0)
                return OperationResult.Fail("ERROR: Price below 0");

            // quantity validation if your scenario requires it (optional)
            if (_quantity < 0)
                return OperationResult.Fail("ERROR: Quantity below 0");

            return OperationResult.Ok();
        }

        protected override void Perform()
        {
            _createdItem = Stock.AddItem(_itemId, _itemName, _quantity);
        }

        protected override void LogTransaction()
        {
            Log.AddTransactionLog(new TransactionLogEntry(
                "Item Added",
                _createdItem.ID,
                _createdItem.Name,
                _price,
                _createdItem.Quantity,
                _employeeName,
                DateTime.Now));
        }
    }
}
