using C7;
using System;
using System.Collections.Generic;
using System.Text;

namespace C7
{
    internal class StartWiFiCommand : ISmartHomeExecutable
    {
        private WiFi wiFi;
        private string password;

        public StartWiFiCommand(WiFi _wiFi, string _password)
        {
            wiFi = _wiFi;
            password = _password;
        }

        public void Execute()
        {
            wiFi.IsCurrentlyOn = true;
            wiFi.Login(password);
        }
    }
}
