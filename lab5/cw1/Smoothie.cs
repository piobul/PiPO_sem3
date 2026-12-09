using System;
using System.Collections.Generic;
using System.Text;

namespace cw1
{
    internal class Smoothie : Drink
    {
        public Smoothie(string _name, int _calories) : base(_name, _calories) { }

        public override string GetDrinkCategory()
        {
            return "smoothie";
        }

        public override string ToString()
        {
            return base.ToString();
        }
    }
}
