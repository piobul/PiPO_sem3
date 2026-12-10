using System;
using System.Collections.Generic;
using System.Text;

namespace cw1
{
    internal class VendingMachine
    {
        MachineState machineState;
        public VendingMachine()
        {
            machineState = new IdleState(this);
        }

        public void ChangeState(MachineState newState)
        {
            machineState = newState;
        }

        public void InsertCoin() { machineState.InsertCoin(); }
        public void SelectDrink(string drinkName) { machineState.SelectDrink(drinkName); }
        public void CollectDrink() { machineState.CollectDrink(); }
        public void ServiceButton() { machineState.ServiceButton(); }
    }
}
