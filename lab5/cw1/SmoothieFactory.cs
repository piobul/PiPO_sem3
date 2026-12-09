using System;
using System.Collections.Generic;
using System.Text;

namespace cw1
{
    internal class SmoothieFactory : DrinkFactory
    {
        public override Drink Create()
        {
            return new Smoothie("Strawberry", 180);
        }
    }
}
