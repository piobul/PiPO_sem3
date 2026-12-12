using System;

namespace C8
{
    class NoAlert : IWeatherAlert
    {
        public string CurrentDate { get; set; }
        public void Alert() 
		{ 
			Console.WriteLine("Date: " + CurrentDate);
		}
	}
}