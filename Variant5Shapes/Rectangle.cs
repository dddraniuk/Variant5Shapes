using System;

namespace Variant5Shapes
{
    public class Rectangle : Shape
    {
        private double _width;
        private double _height;

        public double Width
        {
            get => _width;
            set => _width = value > 0 ? value : throw new ArgumentException("Ширина має бути бiльшою за 0!");
        }

        public double Height
        {
            get => _height;
            set => _height = value > 0 ? value : throw new ArgumentException("Висота має бути бiльшою за 0!");
        }

        public Rectangle(string color, double width, double height) : base(color)
        {
            Width = width;
            Height = height;
        }

        public override double Area => Width * Height;
        public override double Perimeter => 2 * (Width + Height);

        public override string Draw(int scale)
        {
            string result = "";
            int rows = scale;
            int cols = scale * 3;
            for (int i = 0; i < rows; i++)
            {
                result += new string('#', cols) + "\n";
            }
            return result;
        }
    }
}