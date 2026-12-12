using C8;
using System;
using System.Collections.Generic;
using System.Text;

namespace C8
{
    internal class WindDecorator : Decorator
    {
        public WindDecorator(IWeatherAlert alert) : base(alert) { }

        public override void Alert()
        {
            base.Alert();
            Console.Write("\t Alert: strong wind expected");
        }
    }
}
