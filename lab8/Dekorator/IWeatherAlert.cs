using System;

namespace C8
{
	interface IWeatherAlert
    {
        string CurrentDate { get; set; }
        void Alert();
    }
}