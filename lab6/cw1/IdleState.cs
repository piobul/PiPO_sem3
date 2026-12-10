using System;
using System.Collections.Generic;
using System.Text;

namespace cw1
{
    internal class IdleState : MachineState
    {
        public IdleState(VendingMachine vendingMachine) : base(vendingMachine) { }

        public override void InsertCoin()
        {
            Console.WriteLine("Coin inserted");
            machine.ChangeState(new HasCoinState(machine));
        }

        public override void SelectDrink(string drinkName)
        {
            Console.WriteLine("Insert coin!");
        }

        public override void CollectDrink() { }

        public override void ServiceButton()
        {
            Console.WriteLine("Entering service mode...");
            machine.ChangeState(new OutOfOrderState(machine));
        }
    }
}
