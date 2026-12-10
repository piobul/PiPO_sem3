using System;
using System.Collections.Generic;
using System.Text;

namespace cw1
{
    internal class HasCoinState : MachineState
    {
        public HasCoinState(VendingMachine vendingMachine) : base(vendingMachine) { }

        public override void InsertCoin()
        {
            Console.WriteLine("Coin is already inserted");
        }

        public override void SelectDrink(string drinkName)
        {
            Console.WriteLine("Drink is getting ready...");
            machine.ChangeState(new DispensingState(machine));
        }

        public override void CollectDrink()
        {
            Console.WriteLine("Choose a drink");
        }

        public override void ServiceButton()
        {
            Console.WriteLine("Retrieve coin please");
            Console.WriteLine("Entering service mode...");
            machine.ChangeState(new OutOfOrderState(machine));
        }
    }
}
