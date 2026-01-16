using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

public class Triangle : Shape
{
    protected double a, b, c;

    public Triangle(double sideA, double sideB, double sideC)
    {
        a = sideA;
        b = sideB;
        c = sideC;
    }

    public override double CalculatePerimeter()
    {
        return a + b + c;
    }

    public override double CalculateArea()
    {
        double p = (a + b + c) / 2;
        return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
    }

    public override string GetInfo()
    {
        return "Трикутник зі сторонами " + a + ", " + b + ", " + c;
    }
}
