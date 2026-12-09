using System;
using System.Collections.Generic;
using System.Text;

namespace cw1
{
    internal abstract class Drink
    {
        protected string name;
        protected int calories;

        public Drink(string _name, int _calories)
        {
            name = _name;
            if(_calories >= 0)
            {
                calories = _calories;
            } else
            {
                throw new ArgumentException("Calories cannot be negative");
            }
        }

        public virtual string GetDrinkCategory()
        {
            return "unspecified drink";
        }

        public override string ToString()
        {
            return ("Type: " + GetDrinkCategory() + ", Name: " + name + ", Calories: " + calories);
        }
    }
}
