using System;
using System.Collections.Generic;
using System.Text;

namespace cw1
{
    internal class CafeBarista
    {
        private CoffeeFactory coffeeFactory;

        public CafeBarista(CoffeeFactory _coffeeFactory)
        {
            coffeeFactory = _coffeeFactory;
        }

        public void Serve()
        {
            Drink coffee = coffeeFactory.Create();
            Console.WriteLine("Witaj w CafeFactory. Oto twoja kawa!");
            Console.WriteLine(coffee);
        }
    }
}
