using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Rectangle : Shape
{
    protected double width;
    protected double height;

    public Rectangle(double w, double h)
    {
        width = w;
        height = h;
    }

    public override double CalculateArea()
    {
        return width * height;
    }

    public override double CalculatePerimeter()
    {
        return 2 * (width + height);
    }

    public override string GetInfo()
    {
        return "Прямокутник " + width + "x" + height;
    }
}
