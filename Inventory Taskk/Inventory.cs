using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory_Taskk
{
    class Inventory<T>
    {
        private List<T> _item;
        public Inventory()
        {
            _item = new List<T>();
        }

        public void AddItem(T item)
        {
            _item.Add(item);
        }

        public void RemoveItem(T item)
        {
            if (_item.Contains(item))
            {

                _item.Remove(item);
            }
            else
            {
                Console.WriteLine("Item is not found in the inventory.");
            }

        }
        public void GetAllItems()
        {
            foreach (T item in _item)
            {
                Console.WriteLine(item);
            }
        }

        public T FindByIndex(int index)
        {
            if (index >= 0 && index < _item.Count)
            {
                return _item[index];
            }
            Console.WriteLine("Index out of range");
            return default(T);
        }
    }
}
