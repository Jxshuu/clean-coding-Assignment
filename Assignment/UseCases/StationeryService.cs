using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment.UseCases
{
    public class StationeryService
    {
        private readonly EmployeeManager _employees;
        private readonly StockManager _stock;
        private readonly TransactionLogManager _log;

        public StationeryService(EmployeeManager employees, StockManager stock, TransactionLogManager log)
        {
            _employees = employees;
            _stock = stock;
            _log = log;
        }

        public OperationResult AddItemToStock(string employeeName, int itemId, string itemName, int quantity, double price)
        {
            if (_employees.FindEmployee(employeeName) == null)
                return OperationResult.Fail("ERROR: Employee not found");

            if (price < 0)
                return OperationResult.Fail("ERROR: Price below 0");

            try
            {
                Item item = _stock.AddItem(itemId, itemName, quantity);

                _log.AddTransactionLog(new TransactionLogEntry(
                    "Item Added", item.ID, item.Name, price, item.Quantity, employeeName, DateTime.Now));

                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }

        public OperationResult AddQuantityToItem(string employeeName, int itemId, int quantityToAdd, double price)
        {
            if (_employees.FindEmployee(employeeName) == null)
                return OperationResult.Fail("ERROR: Employee not found");

            Item item = _stock.FindItem(itemId);
            if (item == null)
                return OperationResult.Fail("ERROR: Item not found");

            if (price < 0)
                return OperationResult.Fail("ERROR: Price below 0");

            try
            {
                item.AddQuantity(quantityToAdd);

                _log.AddTransactionLog(new TransactionLogEntry(
                    "Quantity Added", item.ID, item.Name, price, quantityToAdd, employeeName, DateTime.Now));

                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }

        public OperationResult TakeQuantityFromItem(string employeeName, int itemId, int quantityToRemove)
        {
            if (_employees.FindEmployee(employeeName) == null)
                return OperationResult.Fail("ERROR: Employee not found");

            Item item = _stock.FindItem(itemId);
            if (item == null)
                return OperationResult.Fail("ERROR: Item not found");

            try
            {
                item.RemoveQuantity(quantityToRemove);

                _log.AddTransactionLog(new TransactionLogEntry(
                    "Quantity Removed", item.ID, item.Name, -1, quantityToRemove, employeeName, DateTime.Now));

                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }
    }
}
