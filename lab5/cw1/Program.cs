namespace cw1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<DrinkFactory> factoryList = new List<DrinkFactory>();
            factoryList.Add(new CoffeeFactory());
            factoryList.Add(new TeaFactory());
            factoryList.Add(new SmoothieFactory());

            foreach(DrinkFactory fac in factoryList)
            {
                Drink drink = fac.Create();
                Console.WriteLine(drink);
            }

            Console.WriteLine("=====================");

            CafeBarista cafeBarista = new CafeBarista(new CoffeeFactory());

            for(int i = 0; i < 3; i++ )
            {
                cafeBarista.Serve();
            }

            Console.WriteLine("=====================");

            List<ComboFactory> comboFactories = new List<ComboFactory>();
            comboFactories.Add(new MorningComboFactory());
            comboFactories.Add(new AfternoonComboFactory());
            string[] moods = { "energetic", "healthy", "sweet" };

            foreach (ComboFactory comboFac in comboFactories)
            {
                foreach (string mood in moods)
                {
                    comboFac.Mood = mood;
                    Drink d = comboFac.CreateDrink();
                    Snack s = comboFac.CreateSnack();

                    Console.WriteLine("Drink: " + d);
                    Console.WriteLine("Snack: " + (s == null ? "brak przekaski" : s.ToString()));
                }
            }

        }
    }
}
