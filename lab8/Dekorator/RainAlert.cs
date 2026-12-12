using System;

namespace C8
{
    class RainAlert : IWeatherAlert
    {
        public string CurrentDate { get; set; }
        public void Alert()
        {
            Console.WriteLine("Date: " + CurrentDate);
			Console.Write("\t Alert: rain expected");
        }
    }
}