using System;
using System.Collections.Generic;
using System.Text;

namespace zaddom
{
    internal interface IComplex
    {
        double Modulus { get; }
        double Phase { get; }
    }
}
