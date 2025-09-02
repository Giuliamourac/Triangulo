using System.Formats.Asn1;
using System.Runtime.CompilerServices;

namespace triangulo
{
    class Program
    {
        static void Main(string[] args)
        {
            double sPerimetroX = 0;
            double sPerimetroY = 0;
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

            sPerimetroX = (x.A + x.B + x.C)/ 2.0;
            sPerimetroY = (y.A + y.B + y.C)/ 2.0;

            areaX = Math.Sqrt(sPerimetroX * (sPerimetroX - x.A) * (sPerimetroX - x.B) * (sPerimetroX - x.C));
            areaY = Math.Sqrt(sPerimetroY * (sPerimetroX - y.A) * (sPerimetroY - y.B) * (sPerimetroY - y.C));

            Console.WriteLine($"A area do triangulo X e: {areaX}");
            Console.WriteLine($"A area do triangulo Y e: {areaY}");
        }
    }
}