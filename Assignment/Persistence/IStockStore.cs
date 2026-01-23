using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment.Persistence
{
    public interface IStockStore
    {
        Item AddItem(int id, string name, int quantity);
        Item FindItem(int id);
        IEnumerable<Item> GetItems();

        // Important for DB: update quantities via store, not by mutating Item in memory
        void UpdateQuantity(int itemId, int newQuantity);
    }
}
