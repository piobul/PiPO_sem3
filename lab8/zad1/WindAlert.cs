using System;
using System.Collections.Generic;
using System.Text;

namespace C8
{
    internal class WindAlert : IWeatherAlert
    {
        public string CurrentDate { get; set; }
        public void Alert()
        {
            Console.WriteLine("Date: " + CurrentDate);
            Console.Write("\t Alert: wind expected");
        }
    }
}
