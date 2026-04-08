using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory_Taskk
{
    class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }

        public override string ToString()
        {
            return $"Product Name: {Name}, Price: {Price}";
        }

    }
}
