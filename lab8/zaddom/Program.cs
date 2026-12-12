using System;
using System.Collections.Generic;

namespace zaddom
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ComplexNumber z1 = new ComplexNumber(3, 4);
            ComplexNumber z2 = new ComplexNumber(1, -2);
            ComplexNumber z3 = new ComplexNumber(-2, 2);

            Console.WriteLine("z1 modulus: " + z1.Modulus);
            Console.WriteLine("z1 phase: " + z1.Phase);

            ComplexComposite suma1 = new ComplexComposite();
            suma1.Add(z1);
            suma1.Add(z2);
            suma1.Add(z3);
            Console.WriteLine("suma1 modulus: " + suma1.Modulus);
            Console.WriteLine("suma1 phase: " + suma1.Phase);

            suma1.Remove(z2);
            Console.WriteLine("suma1-z2 modulus: " + suma1.Modulus);
            Console.WriteLine("suma1-z2 phase: " + suma1.Phase);

            ComplexNumber z4 = new ComplexNumber(1, -1);
            ComplexNumber z5 = new ComplexNumber(-2, 4);
            ComplexComposite suma2 = new ComplexComposite();
            suma2.Add(z4);
            suma2.Add(z5);
            suma1.Add(suma2);
            Console.WriteLine("suma1 modulus: " + suma1.Modulus);
            Console.WriteLine("suma1 phase: " + suma1.Phase);

        }
    }
}
