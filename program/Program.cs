using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace program
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Egyik szám: ");
            int a = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Másik szám: ");
            int b = Convert.ToInt32(Console.ReadLine());

            int osszeg = a + b;
            Console.WriteLine($"{a} + {b} = {osszeg}");

            int szorzat = a * b;
            Console.WriteLine($"{a} * {b} = {szorzat}");

            double hanyados= (double) a / b;
            Console.WriteLine($"{a} / {b} = {hanyados}");

            int kulonbseg = a - b;
            Console.WriteLine($"{a} - {b} = {kulonbseg}");

            int maradek = a % b;
            Console.WriteLine($"{a} % {b} = {maradek}");
        }
    }
}
