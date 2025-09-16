using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1oop
{
    class Figure
    {
        private Point[] points;

        public Figure(Point A1, Point A2, Point A3)
        {
            points = new Point[] { A1, A2, A3 };
        }
        public Figure(Point A1, Point A2, Point A3, Point A4)
        {
            points = new Point[] { A1, A2, A3, A4 };
        }
        public Figure(Point A1, Point A2, Point A3, Point A4, Point A5)
        {
            points = new Point[] { A1, A2, A3, A4, A5 };
        }
        public double LengthSide(Point A, Point B)
        {
            return Math.Sqrt(Math.Pow(A.X - B.X, 2) + Math.Pow(A.Y - B.Y, 2));
        }
        public void EasyMath()
        {
            double perimeter = 0;
            for (int i = 0; i < points.Length; i++)
            {
                Point A = points[i];
                Point B = points[(i + 1) % points.Length];
                perimeter += LengthSide(A, B);
            }
            Console.WriteLine($"Фігура: {points.Length}-кутник, Периметр = {perimeter:F2}");
        }
    }
    public class Point
    {
        private int x;
        private int y;
        private string name;
        public int X
        {
            get
            {
                return x;
            }
        }
        public int Y
        {
            get
            {
                return y;
            }
        }
        public string Name { get { return name; } }
        public Point(int x, int y, string name)
        {
            this.x = x;
            this.y = y;
            this.name = name;
        }
    }
    public class Math3 
    {
        public static void TherdMath()
        {
            Point A = new Point(0, 0, "A");
            Point B = new Point(4, 0, "B");
            Point C = new Point(4, 3, "C");
            Point D = new Point(0, 3, "D");

            Figure rectangle = new Figure(A, B, C, D);

            rectangle.EasyMath();
        }
    }
}
