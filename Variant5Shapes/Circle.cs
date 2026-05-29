using System;

namespace Variant5Shapes
{
    public class Circle : Shape
    {
        private double _radius;

        public double Radius
        {
            get => _radius;
            set => _radius = value > 0 ? value : throw new ArgumentException("Радiус має бути бiльшим за 0!");
        }

        public Circle(string color, double radius) : base(color)
        {
            Radius = radius;
        }

        public override double Area => Math.PI * Radius * Radius;
        public override double Perimeter => 2 * Math.PI * Radius;

        public override string Draw(int scale)
        {
            string result = "";
            double r = scale;
            for (double y = -r; y <= r; y++)
            {
                for (double x = -r * 2; x <= r * 2; x++)
                {
                    double d = Math.Sqrt((x / 2.0) * (x / 2.0) + y * y);
                    if (d > r - 0.5 && d < r + 0.5) result += "*";
                    else result += " ";
                }
                result += "\n";
            }
            return result;
        }
    }
}