using Assignment.Persistence;
using Assignment.Reports;

namespace Assignment.UseCases
{
    public class ApplicationFacade
    {
        public StationeryService StationeryService { get; }
        public FinancialReportGenerator FinancialReportGenerator { get; }
        public IStockStore StockStore { get; }
        public ITransactionLogStore TransactionLogStore { get; }

        public ApplicationFacade(IEmployeeStore employees, IStockStore stock, ITransactionLogStore log)
        {
            StockStore = stock;
            TransactionLogStore = log;
            StationeryService = new StationeryService(employees, stock, log);
            FinancialReportGenerator = new FinancialReportGenerator(log);
        }
    }
}
