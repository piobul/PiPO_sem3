using System;
using System.Collections.Generic;
using System.Text;

namespace zaddom
{
    internal class TripScheduler
    {
        public List<IVisitTouristAttraction> Plan { get; set; } = new List<IVisitTouristAttraction>();

        public void Trip()
        {
            foreach(IVisitTouristAttraction attraction in Plan)
            {
                attraction.Visit();
            }
        }
    }
}
