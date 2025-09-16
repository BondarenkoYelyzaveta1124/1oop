using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1oop
{
    class PointXY
    {
        public double X { get; set; }
        public double? Y { get; set; }
    }
    class Function
    {
        public double Start { get; set; }
        public double End { get; set; }
        public double Step { get; set; }
        public List<PointXY> Values { get; private set; }
        public void Fill()
        {
            Values = new List<PointXY>();
            for (double x = Start; x <= End; x += Step)
            {
                double? y = null;
                if (x <= -10)
                    y = Math.Tan(Math.Sqrt(Math.Sin(x))) - 0.2;
                else if (x > -5)
                {
                    double inside = 9 - x * x;
                    if (inside > 0)
                    {
                        double ln = Math.Log(inside);
                        if (ln >= 0 && ln <= 1)
                            y = Math.Acos(Math.Sqrt(ln));
                    }
                }
                Values.Add(new PointXY { X = x, Y = y });
            }
        }
        public void Print()
        {
            foreach (var point in Values)
            {
                if (point.Y.HasValue)
                    Console.WriteLine($"x = {point.X:F2}, y = {point.Y:F5}");
                else
                    Console.WriteLine($"x = {point.X:F2}, y does not exist");
            }
        }
    }
    public class PrintLast
    {
        public static void LastExe()
        {
            var f = new Function { Start = -15, End = 5, Step = 1 };
            f.Fill();
            f.Print();
        }
    }    
}
