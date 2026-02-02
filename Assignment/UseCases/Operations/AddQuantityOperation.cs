using System;
using Assignment.Persistence;

namespace Assignment.UseCases.Operations
{
    public class AddQuantityOperation : StockOperationTemplate
    {
        private readonly string _employeeName;
        private readonly int _itemId;
        private readonly int _quantityToAdd;
        private readonly double _price;

        private Item _item;

        public AddQuantityOperation(IEmployeeStore employees, IStockStore stock, ITransactionLogStore log,
            string employeeName, int itemId, int quantityToAdd, double price)
            : base(employees, stock, log)
        {
            _employeeName = employeeName;
            _itemId = itemId;
            _quantityToAdd = quantityToAdd;
            _price = price;
        }

        protected override OperationResult Validate()
        {
            if (Employees.FindEmployee(_employeeName) == null)
                return OperationResult.Fail("ERROR: Employee not found");

            _item = Stock.FindItem(_itemId);
            if (_item == null)
                return OperationResult.Fail("ERROR: Item not found");

            if (_price < 0)
                return OperationResult.Fail("ERROR: Price below 0");

            if (_quantityToAdd <= 0)
                return OperationResult.Fail("ERROR: Quantity must be > 0");

            return OperationResult.Ok();
        }

        protected override void Perform()
        {
            int newQty = _item.Quantity + _quantityToAdd;
            Stock.UpdateQuantity(_itemId, newQty);
        }

        protected override void LogTransaction()
        {
            Log.AddTransactionLog(new TransactionLogEntry(
                "Quantity Added",
                _item.ID,
                _item.Name,
                _price,
                _quantityToAdd,
                _employeeName,
                DateTime.Now));
        }
    }
}
