using System;
using System.Collections.Generic;
using System.Text;

namespace cw1
{
    internal abstract class MachineState
    {
        protected VendingMachine machine;
        public MachineState(VendingMachine vendingMachine) 
        {
            machine = vendingMachine;
        }

        public abstract void InsertCoin();
        public abstract void SelectDrink(string drinkName);
        public abstract void CollectDrink();
        public abstract void ServiceButton();
    }
}
