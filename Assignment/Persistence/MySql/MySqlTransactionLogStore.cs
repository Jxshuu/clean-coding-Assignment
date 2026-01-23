using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace Assignment.Persistence.MySql
{
    public class MySqlTransactionLogStore : MySqlDatabaseGateway, ITransactionLogStore
    {
        public void AddTransactionLog(TransactionLogEntry entry)
        {
            using var conn = GetConnection();
            using var cmd = new MySqlCommand(
                @"INSERT INTO transaction_log
                  (typeOfTransaction, itemId, itemName, itemPrice, quantity, employeeName, dateAdded)
                  VALUES (@type, @itemId, @itemName, @price, @qty, @emp, @date)", conn);

            cmd.Parameters.AddWithValue("@type", entry.TypeOfTransaction);
            cmd.Parameters.AddWithValue("@itemId", entry.ItemID);
            cmd.Parameters.AddWithValue("@itemName", entry.ItemName);
            cmd.Parameters.AddWithValue("@price", entry.ItemPrice);
            cmd.Parameters.AddWithValue("@qty", entry.Quantity);
            cmd.Parameters.AddWithValue("@emp", entry.EmployeeName);
            cmd.Parameters.AddWithValue("@date", entry.DateAdded);

            cmd.ExecuteNonQuery();
        }

        public List<TransactionLogEntry> GetTransactionLog()
        {
            using var conn = GetConnection();
            using var cmd = new MySqlCommand(
                @"SELECT typeOfTransaction, itemId, itemName, itemPrice, quantity, employeeName, dateAdded
                  FROM transaction_log
                  ORDER BY dateAdded", conn);

            using var r = cmd.ExecuteReader();
            var list = new List<TransactionLogEntry>();

            while (r.Read())
            {
                list.Add(new TransactionLogEntry(
                    r.GetString(0),
                    r.GetInt32(1),
                    r.GetString(2),
                    r.GetDouble(3),
                    r.GetInt32(4),
                    r.GetString(5),
                    r.GetDateTime(6)
                ));
            }
            return list;
        }
    }
}
