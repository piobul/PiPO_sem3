using C8;
using System;
using System.Collections.Generic;
using System.Text;

namespace C8
{
    internal class SnowDecorator : Decorator
    {
        public SnowDecorator(IWeatherAlert alert) : base(alert) { }

        public override void Alert()
        {
            base.Alert();
            Console.Write("\t Alert: strong snow expected");
        }
    }
}
