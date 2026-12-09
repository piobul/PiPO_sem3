using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml.Linq;

namespace cw1
{
    internal class CoffeeFactory : DrinkFactory
    {
        public override Drink Create()
        {
            return new Coffee("Espresso", 15);
        }
    }
}
