using System;
using System.Collections.Generic;
using System.Text;

namespace zaddom
{
    internal class Restaurant
    {
        public void OrderDish(string dish, int portions)
        {
            Console.WriteLine("Zamawiam " + portions + " porcji " + dish);
        }
    }
}
