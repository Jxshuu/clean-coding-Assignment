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

        void UpdateQuantity(int itemId, int newQuantity);
    }
}
