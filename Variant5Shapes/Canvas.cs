using System;
using System.Collections.Generic;

namespace Variant5Shapes
{
    public class Canvas
    {
        private List<Shape> _shapes = new List<Shape>();

        public int Width { get; set; }
        public int Height { get; set; }

        public Canvas(int width, int height)
        {
            Width = width;
            Height = height;
        }

        public void Add(Shape shape)
        {
            _shapes.Add(shape);
        }

        public void Remove(int idx)
        {
            if (idx >= 0 && idx < _shapes.Count)
            {
                _shapes.RemoveAt(idx);
            }
        }

        public List<T> GetByType<T>() where T : Shape
        {
            List<T> result = new List<T>();
            foreach (var s in _shapes)
            {
                if (s is T typedShape)
                {
                    result.Add(typedShape);
                }
            }
            return result;
        }

        public void SortByArea()
        {
            _shapes.Sort((s1, s2) => s1.Area.CompareTo(s2.Area));
        }

        public Dictionary<string, List<Shape>> GetColorGroups()
        {
            var groups = new Dictionary<string, List<Shape>>();
            foreach (var s in _shapes)
            {
                if (!groups.ContainsKey(s.Color))
                {
                    groups[s.Color] = new List<Shape>();
                }
                groups[s.Color].Add(s);
            }
            return groups;
        }

        public void ScaleAll(double factor)
        {
            foreach (var s in _shapes)
            {
                if (s is Circle c) c.Radius *= factor;
                else if (s is Rectangle r) { r.Width *= factor; r.Height *= factor; }
                else if (s is Triangle t) { t.A *= factor; t.B *= factor; t.C *= factor; }
            }
        }

        public void DrawAll()
        {
            char[,] grid = new char[Height, Width];
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++) grid[y, x] = ' ';
            }

            foreach (var s in _shapes)
            {
                if (s.X >= 0 && s.X < Width && s.Y >= 0 && s.Y < Height)
                {
                    char marker = '•'; 
                    if (s is Circle) marker = 'O';
                    else if (s is Rectangle) marker = '#';
                    else if (s is Triangle) marker = '^';

                    grid[s.Y, s.X] = marker;
                }
            }

            Console.WriteLine("+" + new string('-', Width) + "+");

            for (int y = 0; y < Height; y++)
            {
                Console.Write("|");
                for (int x = 0; x < Width; x++)
                {
                    Console.Write(grid[y, x]);
                }
                Console.WriteLine("|");
            }

            Console.WriteLine("+" + new string('-', Width) + "+");
        }

        public void PrintReport()
        {
            Console.WriteLine("\n" + new string('=', 65));
            Console.WriteLine(string.Format("| {0,-15} | {1,-10} | {2,-8} | {3,-5} | {4,-5} |", "Тип фiгури", "Колiр", "Площа", "X", "Y"));
            Console.WriteLine(new string('-', 65));

            foreach (var s in _shapes)
            {
                Console.WriteLine(string.Format("| {0,-15} | {1,-10} | {2,-8:F2} | {3,-5} | {4,-5} |",
                    s.GetType().Name, s.Color, s.Area, s.X, s.Y));
            }
            Console.WriteLine(new string('=', 65));
        }
    }
}