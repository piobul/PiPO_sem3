using System;
using System.Collections.Generic;
using System.Text;

namespace cw1
{
    internal class OutOfOrderState : MachineState
    {
        public OutOfOrderState(VendingMachine vendingMachine) : base(vendingMachine) { }

        public override void InsertCoin()
        {
            Console.WriteLine("Machine is out of order");
        }

        public override void SelectDrink(string drinkName)
        {
            Console.WriteLine("Machine is out of order");
        }

        public override void CollectDrink() { }

        public override void ServiceButton()
        {
            Console.WriteLine("Exiting service mode...");
            machine.ChangeState(new IdleState(machine));
        }
    }
}
