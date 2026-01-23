using System;
using System.Collections.Generic;
using Assignment.Persistence;

namespace Assignment
{
    public class StockManager : IStockStore
    {
        private Dictionary<int, Item> items;

        public int NumberOfItemsInStock
        {
            get
            {
                return items.Count;
            }
        }

        public StockManager()
        {
            items = new Dictionary<int, Item>();
        }

        public Item AddItem(int id, string name, int quantity)
        {
            if (FindItem(id) != null)
            {
                throw new Exception("Item is already in stock. Quantity NOT updated");
            }

            Item i = new Item(id, name, quantity, DateTime.Now);
            items.Add(i.ID, i);
            return i;
        }

        public Item FindItem(int itemId)
        {
            try
            {
                return items[itemId];
            }
            catch (KeyNotFoundException)
            {
                return null;
            }
        }

        public IEnumerable<Item> GetItems()
        {
            return items.Values;
        }

        public void UpdateQuantity(int itemId, int newQuantity)
        {
            Item item = FindItem(itemId);
            if (item == null)
                throw new Exception("ERROR: Item not found");

            if (newQuantity < 0)
                throw new Exception("ERROR: Quantity below 0");

            // Update via existing domain methods so it works even if Quantity has no setter
            int diff = newQuantity - item.Quantity;
            if (diff > 0) item.AddQuantity(diff);
            else if (diff < 0) item.RemoveQuantity(-diff);
        }
    }
}
