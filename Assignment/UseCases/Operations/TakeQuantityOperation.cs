using System;
using Assignment.Persistence;

namespace Assignment.UseCases.Operations
{
    public class TakeQuantityOperation : StockOperationTemplate
    {
        private readonly string _employeeName;
        private readonly int _itemId;
        private readonly int _quantityToRemove;

        private Item _item;

        public TakeQuantityOperation(IEmployeeStore employees, IStockStore stock, ITransactionLogStore log,
            string employeeName, int itemId, int quantityToRemove)
            : base(employees, stock, log)
        {
            _employeeName = employeeName;
            _itemId = itemId;
            _quantityToRemove = quantityToRemove;
        }

        protected override OperationResult Validate()
        {
            if (Employees.FindEmployee(_employeeName) == null)
                return OperationResult.Fail("ERROR: Employee not found");

            _item = Stock.FindItem(_itemId);
            if (_item == null)
                return OperationResult.Fail("ERROR: Item not found");

            if (_quantityToRemove <= 0)
                return OperationResult.Fail("ERROR: Quantity must be > 0");

            int newQty = _item.Quantity - _quantityToRemove;
            if (newQty < 0)
                return OperationResult.Fail("ERROR: Not enough stock");

            return OperationResult.Ok();
        }

        protected override void Perform()
        {
            int newQty = _item.Quantity - _quantityToRemove;
            Stock.UpdateQuantity(_itemId, newQty);
        }

        protected override void LogTransaction()
        {
            Log.AddTransactionLog(new TransactionLogEntry(
                "Quantity Removed",
                _item.ID,
                _item.Name,
                -1,
                _quantityToRemove,
                _employeeName,
                DateTime.Now));
        }
    }
}
