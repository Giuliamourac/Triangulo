using System;

class Triangulo
{
    public double A;
    public double B;
    public double C;

    public double Calculo()
    {
        double perimetro = (A + B + C) / 2.0;
        double area = Math.Sqrt(perimetro * (perimetro - A) * (perimetro - B) * (perimetro - C));

        return area;
    }
}