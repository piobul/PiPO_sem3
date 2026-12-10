using System;
using System.Collections.Generic;
using System.Text;

namespace cw1
{
    internal class Coffee : Drink
    {
        private string roastLevel;

        public Coffee(string _name, int _calories) : this(_name, _calories, "medium") { }

        public Coffee(string _name, int _calories, string _roastLvl) : base(_name, _calories)
        {
            roastLevel = _roastLvl;
        }

        public override string GetDrinkCategory()
        {
            return "coffee";
        }

        public override string ToString()
        {
            return base.ToString() + ", Wypalenie: " + roastLevel;
        }
    }
}
