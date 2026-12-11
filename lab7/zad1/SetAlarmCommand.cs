using C7;
using System;
using System.Collections.Generic;
using System.Text;

namespace C7
{
    internal class SetAlarmCommand : ISmartHomeExecutable
    {
        private SecurityAlarm securityAlarm;
        private string password;

        public SetAlarmCommand(SecurityAlarm _securityAlarm, string _password)
        {
            securityAlarm = _securityAlarm;
            password = _password;
        }

        public void Execute()
        {
            securityAlarm.Lock(password);
        }
    }
}
