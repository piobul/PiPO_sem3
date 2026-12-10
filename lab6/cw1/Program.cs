namespace cw1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            VendingMachine vendingMachine = new VendingMachine();
            vendingMachine.InsertCoin();
            vendingMachine.SelectDrink("kapuczono");
            vendingMachine.CollectDrink();
            vendingMachine.ServiceButton();
            vendingMachine.ServiceButton();
            vendingMachine.SelectDrink("kakłko?");
            vendingMachine.CollectDrink();
        }
    }
}
