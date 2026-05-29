using System;

namespace Variant5Shapes
{
    public class Triangle : Shape
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }

        public Triangle(string color, double a, double b, double c) : base(color)
        {
            if (a + b <= c || a + c <= b || b + c <= a)
                throw new ArgumentException("Трикутник iз такими сторонами не iснує!");
            A = a; B = b; C = c;
        }

        public override double Perimeter => A + B + C;

        public override double Area
        {
            get
            {
                double p = Perimeter / 2;
                return Math.Sqrt(p * (p - A) * (p - B) * (p - C));
            }
        }

        public override string Draw(int scale)
        {
            string result = "";
            for (int i = 0; i < scale; i++)
            {
                result += new string(' ', scale - i - 1) + new string('*', 2 * i + 1) + "\n";
            }
            return result;
        }
    }
}