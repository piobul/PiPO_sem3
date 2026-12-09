using System;
using System.Collections.Generic;
using System.Text;

namespace cw1
{
    internal class TeaFactory : DrinkFactory
    {
        public override Drink Create()
        {
            return new Tea("Green Tea", 15);
        }
    }
}
