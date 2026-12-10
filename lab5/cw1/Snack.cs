using System;
using System.Collections.Generic;
using System.Text;

namespace cw1
{
    public abstract class Snack{ }

    public class Croissant : Snack
    {
        public override string ToString()
        {
            return "Croissant";
        }
    }

    public class OatBar : Snack
    {
        public override string ToString()
        {
            return "OatBar";
        }
    }

    public class Cheesecake : Snack
    {
        public override string ToString()
        {
            return "Cheesecake";
        }
    }
}
