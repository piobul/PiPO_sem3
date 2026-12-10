using System;
using System.Collections.Generic;
using System.Text;

namespace cw1
{
    internal abstract class ComboFactory
    {
        protected string mood = "energetic";

        public string Mood
        {
            get { return mood; }
            set
            {
                if (value == "energetic" || value == "healthy" || value == "sweet")
                {
                    mood = value; 
                } else
                {
                    Console.WriteLine($"Nieznany tryb: {value}");
                }
            }
        }

        public abstract Drink CreateDrink();
        public abstract Snack CreateSnack();
    }
}
