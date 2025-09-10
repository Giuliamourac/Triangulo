using System.Formats.Asn1;
using System.Runtime.CompilerServices;

namespace triangulo
{
    class Program
    {
        static void Main(string[] args)
        {
            double areaX = 0;
            double areaY = 0;

            Triangulo x, y;

            x = new Triangulo();
            y = new Triangulo();

            Console.WriteLine("Digite as 3 medidas de um triangulo X:");
            x.A = Convert.ToDouble(Console.ReadLine()!);
            x.B = Convert.ToDouble(Console.ReadLine()!);
            x.C = Convert.ToDouble(Console.ReadLine()!);

            Console.WriteLine("Digite as 3 medidas de um triangulo Y:");
            y.A = Convert.ToDouble(Console.ReadLine()!);
            y.B = Convert.ToDouble(Console.ReadLine()!);
            y.C = Convert.ToDouble(Console.ReadLine()!);

            areaX = x.Calculo();
            areaY = y.Calculo();

            Console.WriteLine($"A area do triangulo X e: {areaX}");
            Console.WriteLine($"A area do triangulo Y e: {areaY}");
        }
    }
}