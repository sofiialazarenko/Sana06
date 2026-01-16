using System;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        Shape[] shapes = new Shape[5];
        shapes[0] = new Circle(5);
        shapes[1] = new Rectangle(4, 6);
        shapes[2] = new Triangle(3, 4, 5);
        shapes[3] = new Circle(2.5);
        shapes[4] = new Rectangle(10, 2);

        Shape maxAreaShape = shapes[0];

        Console.WriteLine("=== СПИСОК ФІГУР ===\n");

        for (int i = 0; i < shapes.Length; i++)
        {
            Console.WriteLine(shapes[i].GetInfo());
            Console.WriteLine("Площа: " + shapes[i].CalculateArea());
            Console.WriteLine("Периметр: " + shapes[i].CalculatePerimeter());
            Console.WriteLine("-------------------------");

            if (shapes[i].CalculateArea() > maxAreaShape.CalculateArea())
            {
                maxAreaShape = shapes[i];
            }
        }

        Console.WriteLine("\nФІГУРА З НАЙБІЛЬШОЮ ПЛОЩЕЮ:");
        Console.WriteLine(maxAreaShape.GetInfo());
        Console.WriteLine("Площа: " + maxAreaShape.CalculateArea());

        Console.ReadKey();
    }
}