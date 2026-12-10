using System;
using System.Collections.Generic;
using System.Text;

namespace cw1
{
    internal class MorningComboFactory : ComboFactory
    {
        public override Drink CreateDrink()
        {
            switch(mood)
            {
                case "energetic":
                    return new Coffee("Espresso", 15, "dark");
                
                case "healthy":
                    return new Smoothie("Green Detox", 150);
                
                case "sweet":
                    return new Coffee("Latte", 140, "light");

                default:
                    return null;
                
            }

        }

        public override Snack CreateSnack()
        {
            switch (mood)
            {
                case "energetic":
                    return null;

                case "healthy":
                    return new OatBar();

                case "sweet":
                    return new Croissant();

                default:
                    return null;

            }
        }
    }
}
