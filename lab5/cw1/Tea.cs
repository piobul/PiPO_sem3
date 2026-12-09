using System;
using System.Collections.Generic;
using System.Text;

namespace cw1
{
    internal class Tea : Drink
    {
        public Tea(string _name, int _calories) : base(_name, _calories) { }

        public override string GetDrinkCategory()
        {
            return "tea";
        }

        public override string ToString()
        {
            return base.ToString();
        }
    }
}
