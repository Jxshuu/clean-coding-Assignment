using System;
using Assignment.Persistence;

namespace Assignment.UseCases.Operations
{
    public abstract class StockOperationTemplate
    {
        protected readonly IEmployeeStore Employees;
        protected readonly IStockStore Stock;
        protected readonly ITransactionLogStore Log;

        protected StockOperationTemplate(IEmployeeStore employees, IStockStore stock, ITransactionLogStore log)
        {
            Employees = employees;
            Stock = stock;
            Log = log;
        }

        public OperationResult Execute()
        {
            var validation = Validate();
            if (!validation.Success) return validation;

            try
            {
                Perform();
                LogTransaction();
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }

        protected abstract OperationResult Validate();
        protected abstract void Perform();
        protected abstract void LogTransaction();
    }
}
