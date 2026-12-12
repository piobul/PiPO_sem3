using System;
using System.Collections.Generic;
using System.Text;

namespace C8
{
    internal abstract class Decorator : IWeatherAlert
    {
        protected IWeatherAlert wrappedAlert;
        public string CurrentDate
        {
            get { return wrappedAlert.CurrentDate; }
            set { wrappedAlert.CurrentDate = value; }
        }

        public Decorator(IWeatherAlert _wrappedAlert)
        {
            wrappedAlert = _wrappedAlert;
        }

        public virtual void Alert()
        {
            wrappedAlert.Alert();
        }
    }
}
