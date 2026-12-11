using C7;
using System;
using System.Collections.Generic;
using System.Text;

namespace C7
{
    internal class WiFiAdapter : WiFi
    {
        private WiFi2 router;
        private string net;

        public WiFiAdapter(WiFi2 _router, string _net) : base(_net, "")
        {
            router = _router;
            net = _net;
        }

        public override void Login(string pwd)
        {
            router.Login(net, pwd);
        }

        public override bool IsCurrentlyOn 
        { 
            get => router.IsCurrentlyOn; 
            set => router.IsCurrentlyOn = value; 
        }
    }
}
