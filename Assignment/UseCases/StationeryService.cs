using Assignment.Persistence;
using Assignment.UseCases.Operations;

namespace Assignment.UseCases
{
    public class StationeryService
    {
        private readonly IEmployeeStore _employees;
        private readonly IStockStore _stock;
        private readonly ITransactionLogStore _log;

        public StationeryService(IEmployeeStore employees, IStockStore stock, ITransactionLogStore log)
        {
            _employees = employees;
            _stock = stock;
            _log = log;
        }

        public OperationResult AddItemToStock(string employeeName, int itemId, string itemName, int quantity, double price)
        {
            var op = new AddItemOperation(_employees, _stock, _log, employeeName, itemId, itemName, quantity, price);
            return op.Execute();
        }

        public OperationResult AddQuantityToItem(string employeeName, int itemId, int quantityToAdd, double price)
        {
            var op = new AddQuantityOperation(_employees, _stock, _log, employeeName, itemId, quantityToAdd, price);
            return op.Execute();
        }

        public OperationResult TakeQuantityFromItem(string employeeName, int itemId, int quantityToRemove)
        {
            var op = new TakeQuantityOperation(_employees, _stock, _log, employeeName, itemId, quantityToRemove);
            return op.Execute();
        }
    }
}
