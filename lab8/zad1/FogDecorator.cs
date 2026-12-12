using C8;
using System;
using System.Collections.Generic;
using System.Text;

namespace C8
{
    internal class FogDecorator : Decorator
    {
        public FogDecorator(IWeatherAlert alert) : base(alert) { }

        public override void Alert()
        {
            base.Alert();
            Console.Write("\t Alert: strong fog expected");
        }
    }
}
