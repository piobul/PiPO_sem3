using System;
using System.Collections.Generic;
using System.Text;

namespace zaddom
{
    internal class VisitStadiumTourCommand : IVisitTouristAttraction
    {
        private StadiumTour stadiumTour;
        private string clubName;

        public VisitStadiumTourCommand(StadiumTour _stadiumTour, string _clubName)
        {
            stadiumTour = _stadiumTour;
            clubName = _clubName;
        }

        public void Visit()
        {
            stadiumTour.VisitClub(clubName);
        }
    }
}
