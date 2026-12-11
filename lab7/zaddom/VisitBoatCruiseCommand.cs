using System;
using System.Collections.Generic;
using System.Text;

namespace zaddom
{
    internal class VisitBoatCruiseCommand : IVisitTouristAttraction
    {
        private BoatCruise boatCruise;
        private int durationMinutes;

        public VisitBoatCruiseCommand(BoatCruise _boatCruise, int _durationMinutes)
        {
            boatCruise = _boatCruise;
            durationMinutes = _durationMinutes;
        }

        public void Visit()
        {
            boatCruise.Sail(durationMinutes);
        }
    }
}
