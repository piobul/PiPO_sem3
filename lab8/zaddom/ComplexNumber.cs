using System;
using System.Collections.Generic;
using System.Text;

namespace zaddom
{
    internal class ComplexNumber : IComplex
    {
        private double Real;
        private double Imag;

        public ComplexNumber(double re, double im)
        {
            Real = re;
            Imag = im;
        }

        public double Modulus
        {
            get { return Math.Sqrt(Real * Real + Imag * Imag); }
        }

        public double Phase
        {
            get { return Math.Atan2(Imag, Real); }
        }
    }
}
