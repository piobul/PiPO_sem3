using System;
using System.Collections.Generic;
using System.Text;

namespace cw1
{
    internal class AfternoonComboFactory : ComboFactory
    {
        public override Drink CreateDrink()
        {
            switch (mood)
            {
                case "energetic":
                    return new Coffee("Americano", 10, "medium");

                case "healthy":
                    return new Tea("Green Tea", 5);

                case "sweet":
                    return new Tea("Earl Grey", 10);

                default:
                    return null;

            }
        }

        public override Snack CreateSnack()
        {
            switch (mood)
            {
                case "energetic":
                    return new OatBar();

                case "healthy":
                    return null;

                case "sweet":
                    return new Cheesecake();

                default:
                    return null;

            }
        }
    }
}
