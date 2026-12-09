using System;
using System.Collections.Generic;
using System.Text;

namespace cw1
{
    internal class Coffee : Drink
    {
        public Coffee(string _name, int _calories) : base(_name, _calories) {}

        public override string GetDrinkCategory()
        {
            return "coffee";
        }

        public override string ToString()
        {
            return base.ToString();
        }
    }
}
