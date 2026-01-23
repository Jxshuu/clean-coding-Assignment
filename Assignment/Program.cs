using System;
using System.Collections.Generic;
using Assignment.Persistence;
using Assignment.Persistence.MySql;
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

        private static readonly IEmployeeStore employeeStore = new MySqlEmployeeStore();
        private static readonly IStockStore stockStore = new MySqlStockStore();
        private static readonly ITransactionLogStore transactionLogStore = new MySqlTransactionLogStore();

        private static readonly StationeryService stationeryService =
            new StationeryService(employeeStore, stockStore, transactionLogStore);



        static void Main(string[] args)
        {
            InitialiseData();

            DisplayMenu();
            int option = GetUserChoice();

            while (option != EXIT)
            {
                switch (option)
                {
                    case ADD_ITEM_TO_STOCK:
                        AddItemToStock();
                        break;
                    case ADD_QUANTITY_TO_ITEM:
                        AddQuantityToItem();
                        break;
                    case TAKE_QUANTITY_FROM_ITEM:
                        TakeQuantityFromItem();
                        break;
                    case VIEW_INVENTORY_REPORT:
                        ViewInventoryReport();
                        break;
                    case VIEW_FINANCIAL_REPORT:
                        ViewFinancialReport();
                        break;
                    case VIEW_TRANSACTION_LOG:
                        ViewTransactionLog();
                        break;
                    case VIEW_PERSONAL_USAGE_REPORT:
                        ViewPersonalUsageReport();
                        break;
                    default:
                        Console.WriteLine("\nThis choice is not recognised.");
                        break;
                }

                DisplayMenu();
                option = GetUserChoice();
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

        private static int GetUserChoice()
        {
            int option = ConsoleReader.ReadInteger("\nOption");
            while (option < ADD_ITEM_TO_STOCK || option > EXIT)
            {
                Console.WriteLine("\nChoice not recognised, Please enter again");
                option = ConsoleReader.ReadInteger("\nOption");
            }
            return option;
        }

        //private static void InitialiseData()
        //{
        //    // Optional: only run this once or you’ll insert duplicates every run.
        //    // For now, simplest approach is: comment this out after first run,
        //    // or clear tables in phpMyAdmin before running again.

        //    employeeStore.AddEmployee(new Employee("Graham"));
        //    employeeStore.AddEmployee(new Employee("Phil"));
        //    employeeStore.AddEmployee(new Employee("Jan"));

        //    Item i1 = stockStore.AddItem(1, "Pencil", 10);
        //    transactionLogStore.AddTransactionLog(
        //        new TransactionLogEntry("Item Added", i1.ID, i1.Name, 0.25f, i1.Quantity, "Graham", DateTime.Now));

        //    Item i2 = stockStore.AddItem(2, "Eraser", 20);
        //    transactionLogStore.AddTransactionLog(
        //        new TransactionLogEntry("Item Added", i2.ID, i2.Name, 0.15f, i2.Quantity, "Phil", DateTime.Now));

        //    // Remove 4 (persist via UpdateQuantity)
        //    int qtyAfterRemove = i2.Quantity - 4;
        //    stockStore.UpdateQuantity(i2.ID, qtyAfterRemove);
        //    transactionLogStore.AddTransactionLog(
        //        new TransactionLogEntry("Quantity Removed", i2.ID, i2.Name, -1, 4, "Graham", DateTime.Now));

        //    // Add 2 (persist via UpdateQuantity)
        //    int qtyAfterAdd = qtyAfterRemove + 2;
        //    stockStore.UpdateQuantity(i2.ID, qtyAfterAdd);
        //    transactionLogStore.AddTransactionLog(
        //        new TransactionLogEntry("Quantity Added", i2.ID, i2.Name, 0.33, 2, "Phil", DateTime.Now));
        //}


        public static void AddItemToStock()
        {
            string employeeName = ConsoleReader.ReadString("\nEmployee Name");
            int itemId = ConsoleReader.ReadInteger("Item ID");
            string itemName = ConsoleReader.ReadString("Item Name");
            int itemQuantity = ConsoleReader.ReadInteger("Item Quantity");
            double itemPrice = ConsoleReader.ReadDouble("Item Price");

            var result = stationeryService.AddItemToStock(employeeName, itemId, itemName, itemQuantity, itemPrice);

            if (!result.Success)
            {
                Console.WriteLine(result.Error);
                return;
            }

            Console.WriteLine("Item Added");
            ViewInventoryReport();
        }


        public static void AddQuantityToItem()
        {
            string employeeName = ConsoleReader.ReadString("\nEmployee Name");
            int itemId = ConsoleReader.ReadInteger("Item ID");
            int quantityToAdd = ConsoleReader.ReadInteger("How many items would you like to add?");
            double itemPrice = ConsoleReader.ReadDouble("Item Price");

            var result = stationeryService.AddQuantityToItem(employeeName, itemId, quantityToAdd, itemPrice);

            if (!result.Success)
            {
                Console.WriteLine(result.Error);
                return;
            }

            Console.WriteLine("Quantity added.");
        }


        public static void TakeQuantityFromItem()
        {
            string employeeName = ConsoleReader.ReadString("\nEmployee Name");
            int itemId = ConsoleReader.ReadInteger("Item ID");
            int quantityToRemove = ConsoleReader.ReadInteger("How many items would you like to remove?");

            var result = stationeryService.TakeQuantityFromItem(employeeName, itemId, quantityToRemove);

            if (!result.Success)
            {
                Console.WriteLine(result.Error);
                return;
            }

            Console.WriteLine("Quantity removed.");
        }


        public static void ViewFinancialReport()
        {
            var generator = new Assignment.Reports.FinancialReportGenerator(transactionLogStore);
            var report = generator.Generate();

            Console.WriteLine("\nFinancial Report:");
            foreach (var line in report.Lines)
            {
                Console.WriteLine("{0}: Total price of item: {1:C}", line.ItemName, line.TotalCost);
            }
            Console.WriteLine("{0}: {1:C}", "Total price of all items", report.GrandTotal);
        }


        private static void ViewInventoryReport()
        {
            Console.WriteLine("\nAll items");
            Console.WriteLine(
                "\t{0, -4} {1, -20} {2, -20}",
                "ID",
                "Name",
                "Quantity");

            foreach (Item i in stockStore.GetItems())
            {
                Console.WriteLine(
                    "\t{0, -4} {1, -20} {2, -20}",
                    i.ID,
                    i.Name,
                    i.Quantity);
            }
        }

        public static void ViewPersonalUsageReport()
        {
            string employeeName = ConsoleReader.ReadString("Employee name");

            Console.WriteLine("\nPersonal Usage Report for {0}", employeeName);
            Console.WriteLine(
                "\t{0, -20} {1, -10} {2, -12} {3, -12}",
                "Date Taken",
                "ID",
                "Name",
                "Quantity Removed");

            foreach (TransactionLogEntry entry in transactionLogStore.GetTransactionLog())
            {
                if (entry.TypeOfTransaction.Equals("Quantity Removed") && entry.EmployeeName == employeeName)
                {
                    Console.WriteLine(
                        "\t{0, -20} {1, -10} {2, -12} {3, -12}",
                        entry.DateAdded,
                        entry.ItemID,
                        entry.ItemName,
                        entry.Quantity);
                }
            }
        }

        private static void ViewTransactionLog()
        {
            List<TransactionLogEntry> tls = transactionLogStore.GetTransactionLog();

            Console.WriteLine("\nTransaction Log:");
            Console.WriteLine(
                "\t{0, -20} {1, -16} {2, -6} {3, -12} {4, -10} {5, -12} {6, -12}",
                "Date",
                "Type",
                "ID",
                "Name",
                "Quantity",
                "Employee",
                "Price");

            foreach (TransactionLogEntry entry in tls)
            {
                Console.WriteLine(
                    "\t{0, -20} {1, -16} {2, -6} {3, -12} {4, -10} {5, -12} {6, -12}",
                    entry.DateAdded.ToString("dd/MM/yyyy"),
                    entry.TypeOfTransaction,
                    entry.ItemID,
                    entry.ItemName,
                    entry.Quantity,
                    entry.EmployeeName,
                    entry.TypeOfTransaction.Equals("Quantity Removed") ? "" : "" + string.Format("{0:C}", entry.ItemPrice));
            }
        }
    }
}
