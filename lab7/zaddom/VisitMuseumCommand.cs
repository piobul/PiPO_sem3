using System;
using System.Collections.Generic;
using System.Text;

namespace zaddom
{
    internal class VisitMuseumCommand : IVisitTouristAttraction
    {
        private Museum museum;
        private string exhibitionName;
        
        public VisitMuseumCommand(Museum _museum, string _exhibitionName)
        {
            museum = _museum;
            exhibitionName = _exhibitionName;
        }

        public void Visit()
        {
            museum.EnterExhibition(exhibitionName);
        }
    }
}
