using System;
using System.Collections.Generic;
using System.Text;

namespace C8
{
    internal class SnowAlert : IWeatherAlert
    {
        public string CurrentDate { get; set; }
        public void Alert()
        {
            Console.WriteLine("Date: " + CurrentDate);
            Console.Write("\t Alert: snow expected");
        }
    }
}
