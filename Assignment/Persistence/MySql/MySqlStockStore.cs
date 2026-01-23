using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace Assignment.Persistence.MySql
{
    public class MySqlStockStore : MySqlDatabaseGateway, IStockStore
    {
        public Item AddItem(int id, string name, int quantity)
        {
            using var conn = GetConnection();

            // check duplicate
            if (FindItem(id) != null)
                throw new Exception("Item is already in stock. Quantity NOT updated");

            using var cmd = new MySqlCommand(
                "INSERT INTO items(id, name, quantity, dateAdded) VALUES (@id, @name, @qty, @dateAdded)", conn);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@qty", quantity);
            cmd.Parameters.AddWithValue("@dateAdded", DateTime.Now);

            cmd.ExecuteNonQuery();
            return new Item(id, name, quantity, DateTime.Now);
        }

        public Item FindItem(int id)
        {
            using var conn = GetConnection();
            using var cmd = new MySqlCommand(
                "SELECT id, name, quantity, dateAdded FROM items WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;

            return new Item(r.GetInt32(0), r.GetString(1), r.GetInt32(2), r.GetDateTime(3));
        }

        public IEnumerable<Item> GetItems()
        {
            using var conn = GetConnection();
            using var cmd = new MySqlCommand(
                "SELECT id, name, quantity, dateAdded FROM items", conn);

            using var r = cmd.ExecuteReader();
            var list = new List<Item>();
            while (r.Read())
            {
                list.Add(new Item(r.GetInt32(0), r.GetString(1), r.GetInt32(2), r.GetDateTime(3)));
            }
            return list;
        }

        public void UpdateQuantity(int itemId, int newQuantity)
        {
            using var conn = GetConnection();
            using var cmd = new MySqlCommand(
                "UPDATE items SET quantity = @qty WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", itemId);
            cmd.Parameters.AddWithValue("@qty", newQuantity);
            cmd.ExecuteNonQuery();
        }
    }
}
