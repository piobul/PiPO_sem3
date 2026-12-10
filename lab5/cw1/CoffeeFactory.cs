using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml.Linq;

namespace cw1
{
    internal class CoffeeFactory : DrinkFactory
    {
        private static readonly Random random = new Random();
        private string[] names = { "Espresso", "Latte Machiato", "Americano", "Cappucino" };
        private string[] roasts = { "light", "medium", "dark" };

        public override Drink Create()
        {
            string name = names[random.Next(names.Length)];
            int calories = random.Next(5, 251);
            string roast = roasts[random.Next(roasts.Length)];

            return new Coffee(name, calories, roast);
        }
    }
}
