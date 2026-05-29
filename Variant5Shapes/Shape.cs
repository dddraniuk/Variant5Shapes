using System;

namespace Variant5Shapes
{
    public abstract class Shape
    {
        protected string _color;

        public int X { get; set; }
        public int Y { get; set; }

        public string Color
        {
            get => _color;
            set => _color = string.IsNullOrWhiteSpace(value) ? "чорний" : value.Trim().ToLower();
        }

        protected Shape(string color, int x = 0, int y = 0)
        {
            Color = color;
            X = x;
            Y = y;
        }

        public abstract double Area { get; }
        public abstract double Perimeter { get; }
        public abstract string Draw(int scale);

        public virtual void PrintInfo()
        {
            Console.WriteLine($"Фiгура: {GetType().Name} | Колiр: {Color} | Площа: {Area:F2} | Периметр: {Perimeter:F2}");
        }

        public static double TotalArea(Shape[] shapes)
        {
            double sum = 0;
            foreach (var s in shapes)
            {
                if (s != null) sum += s.Area;
            }
            return sum;
        }

        public static Shape Largest(Shape[] shapes)
        {
            if (shapes == null || shapes.Length == 0) return null;
            Shape largest = shapes[0];
            for (int i = 1; i < shapes.Length; i++)
            {
                if (shapes[i] != null && shapes[i].Area > largest.Area)
                {
                    largest = shapes[i];
                }
            }
            return largest;
        }
    }
}