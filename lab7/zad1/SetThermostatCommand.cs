using C7;
using System;
using System.Collections.Generic;
using System.Text;

namespace C7
{
    internal class SetThermostatCommand : ISmartHomeExecutable
    {
        private Thermostat thermostat;
        private int setTemperature;

        public SetThermostatCommand(Thermostat _thermostat, int _setTemp)
        {
            thermostat = _thermostat;
            setTemperature = _setTemp;
        }

        public void Execute()
        {
            thermostat.TargetTemperature = setTemperature;
        }
    }
}
