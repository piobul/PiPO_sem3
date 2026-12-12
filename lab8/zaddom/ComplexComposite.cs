using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace zaddom
{
    internal class ComplexComposite : IComplex
    {
        private List<IComplex> complexes = new List<IComplex>();

        public void Add(IComplex component)
        {
            complexes.Add(component);
        }

        public void Remove(IComplex component)
        {
            complexes.Remove(component);
        }

        public double Modulus
        {
            get
            {
                double totalRe = 0;
                double totalIm = 0;
                foreach (IComplex complex in complexes)
                {
                    totalRe += complex.Modulus * Math.Cos(complex.Phase);
                    totalIm += complex.Modulus * Math.Sin(complex.Phase);

                }

                return Math.Sqrt(totalRe * totalRe + totalIm * totalIm);
            }
        }

        public double Phase
        {
            get
            {
                double totalRe = 0;
                double totalIm = 0;
                foreach (IComplex complex in complexes)
                {
                    totalRe += complex.Modulus * Math.Cos(complex.Phase);
                    totalIm += complex.Modulus * Math.Sin(complex.Phase);

                }

                return Math.Atan2(totalIm, totalRe);
            }
        }
    }
}
