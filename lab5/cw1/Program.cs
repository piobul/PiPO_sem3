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
        }
    }
}
