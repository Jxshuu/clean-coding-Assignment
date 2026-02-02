using System;
using System.Collections.Generic;
using Assignment.Persistence.Factory;
using Assignment.UI;
using Assignment.UI.Commands;
using Assignment.UseCases;

namespace Assignment
{
    class Program
    {
        private const int ADD_ITEM_TO_STOCK = 1;
        private const int ADD_QUANTITY_TO_ITEM = 2;
        private const int TAKE_QUANTITY_FROM_ITEM = 3;
        private const int VIEW_INVENTORY_REPORT = 4;
        private const int VIEW_FINANCIAL_REPORT = 5;
        private const int VIEW_TRANSACTION_LOG = 6;
        private const int VIEW_PERSONAL_USAGE_REPORT = 7;
        private const int EXIT = 8;

        static void Main(string[] args)
        {
            PersistenceFactory factory = new MySqlPersistenceFactory();
            var employeeStore = factory.CreateEmployeeStore();
            var stockStore = factory.CreateStockStore();
            var transactionLogStore = factory.CreateTransactionLogStore();

            var app = new ApplicationFacade(employeeStore, stockStore, transactionLogStore);

            //var seeder = new Assignment.Persistence.MySql.DatabaseSeeder(employeeStore, stockStore, transactionLogStore);
            //seeder.Seed();

            IUserIO io = new ConsoleUserIO();

            var commands = new Dictionary<int, IMenuCommand>
            {
                { ADD_ITEM_TO_STOCK, new AddItemCommand(io, app.StationeryService) },
                { ADD_QUANTITY_TO_ITEM, new AddQuantityCommand(io, app.StationeryService) },
                { TAKE_QUANTITY_FROM_ITEM, new TakeQuantityCommand(io, app.StationeryService) },

                { VIEW_INVENTORY_REPORT, new ViewInventoryCommand(io, app.StockStore) },
                { VIEW_FINANCIAL_REPORT, new ViewFinancialReportCommand(app.FinancialReportGenerator) },
                { VIEW_TRANSACTION_LOG, new ViewTransactionLogCommand(app.TransactionLogStore) },
                { VIEW_PERSONAL_USAGE_REPORT, new ViewPersonalUsageReportCommand(io, app.TransactionLogStore) }
            };

            DisplayMenu();
            int option = GetUserChoice(io);

            while (option != EXIT)
            {
                if (commands.ContainsKey(option))
                {
                    commands[option].Execute();
                }
                else
                {
                    Console.WriteLine("\nThis choice is not recognised.");
                }

                DisplayMenu();
                option = GetUserChoice(io);
            }
        }

        private static void DisplayMenu()
        {
            Console.WriteLine("\n{0}. Add item to stock", ADD_ITEM_TO_STOCK);
            Console.WriteLine("{0}. Add quantity to item", ADD_QUANTITY_TO_ITEM);
            Console.WriteLine("{0}. Take quantity from item", TAKE_QUANTITY_FROM_ITEM);
            Console.WriteLine("{0}. View inventory report", VIEW_INVENTORY_REPORT);
            Console.WriteLine("{0}. View financial report", VIEW_FINANCIAL_REPORT);
            Console.WriteLine("{0}. View transaction log", VIEW_TRANSACTION_LOG);
            Console.WriteLine("{0}. View personal usage report", VIEW_PERSONAL_USAGE_REPORT);
            Console.WriteLine("{0}. Exit", EXIT);
        }

        private static int GetUserChoice(IUserIO io)
        {
            int option = io.ReadInt("\nOption");
            while (option < ADD_ITEM_TO_STOCK || option > EXIT)
            {
                Console.WriteLine("\nChoice not recognised, Please enter again");
                option = io.ReadInt("\nOption");
            }
            return option;
        }
    }
}
