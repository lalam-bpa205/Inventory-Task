using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory_Taskk
{
    class User
    {
        public string Username { get; set; }
        public int Age { get; set; }

        public override string ToString()
        {
            return $"Username: {Username}, Age: {Age}";
        }
    }
}
