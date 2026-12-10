using System;
using System.Collections.Generic;
using System.Text;

namespace cw1
{
    internal class DispensingState : MachineState
    {
        public DispensingState(VendingMachine vendingMachine) : base(vendingMachine) { }

        public override void InsertCoin()
        {
            Console.WriteLine("Drink is being dispensed, please wait");
        }

        public override void SelectDrink(string drinkName)
        {
            Console.WriteLine("Drink is being prepared");
        }

        public override void CollectDrink()
        {
            Console.WriteLine("Collect your drink");
            machine.ChangeState(new IdleState(machine));
        }

        public override void ServiceButton() { }
    }
}
