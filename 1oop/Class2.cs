using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1oop
{
    public class Circle
    {
        private double x;
        private double y;
        private double r;
        public Circle(double x, double y, double r)
        {
            this.x = x;
            this.y = y;
            this.r = r;
        }
        private int GetQuadrant()
        {
            if (x > 0 && y > 0) return 1;
            else if (x < 0 && y > 0) return 2;
            else if (x < 0 && y < 0) return 3;
            else if (x > 0 && y < 0) return 4;
            else return 0;
        }
        private double AreaCalc()
        {
            return Math.PI * r * r;
        }
        private double PerimeterCalc()
        {
            return Math.PI * r * 2;
        }
        public int Quadrant
        {
            get { return GetQuadrant(); }
        }
        public double Area
        {
            get { return AreaCalc(); }
        }
        public double Perimeter
        {
            get { return PerimeterCalc(); }
        }
    public static void Input()
        {
            Console.Write("Введіть x координату центра: ");
            double x = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введіть y координату центра: ");
            double y = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введіть радіус кола: ");
            double r = Convert.ToDouble(Console.ReadLine());

            Circle c = new Circle(x, y, r);

            if (c.Quadrant == 0) Console.WriteLine("Центр кола лежить на осі координат.");
            else Console.WriteLine($"Центр кола знаходиться у {c.Quadrant}-му квадранті.");
            Console.WriteLine($"Площа кола: {c.Area:F2}");
            Console.WriteLine($"Довжина кола: {c.Perimeter:F2}");
        }
    }
}