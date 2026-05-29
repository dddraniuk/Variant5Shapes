using System;

namespace Variant5Shapes
{

    class Program

    {
        static void Main(string[] args)
        {
            RunVariantTask();

            Console.WriteLine("\n\n" + new string('=', 70) + "\n\n");

            RunSelfWorkTask();
        }

     
        static void RunVariantTask()
        {
            Console.WriteLine("=== ВАРiАНТНЕ ЗАВДАННЯ 5 ===");

            Shape[] shapes = new Shape[6]
            {
                new Circle("Червоний", 4),
                new Circle("  Синiй  ", 2.5),
                new Rectangle("Зелений", 6, 3),
                new Rectangle("", 4, 2),
                new Triangle("Жовтий", 3, 4, 5),
                new Triangle("Бiлий", 5, 5, 5)
            };

            Console.WriteLine("\n--- Полiморфний виклик PrintInfo() та Draw(3) ---");
            foreach (var s in shapes)
            {
                s.PrintInfo();
                Console.Write(s.Draw(3));
                Console.WriteLine(new string('-', 40));
            }

            double totalArea = Shape.TotalArea(shapes);
            double totalPerimeter = 0;
            foreach (var s in shapes) totalPerimeter += s.Perimeter;

            Console.WriteLine($"\nЗагальна площа: {totalArea:F2}");
            Console.WriteLine($"Загальний периметр: {totalPerimeter:F2}");

            Shape largest = Shape.Largest(shapes);
            Shape smallest = shapes[0];
            for (int i = 1; i < shapes.Length; i++)
            {
                if (shapes[i].Area < smallest.Area) smallest = shapes[i];
            }

            Console.WriteLine($"Найбiльша фiгура: {largest.GetType().Name} (Площа: {largest.Area:F2})");
            Console.WriteLine($"Найменша фiгура: {smallest.GetType().Name} (Площа: {smallest.Area:F2})");

            for (int i = 0; i < shapes.Length - 1; i++)
            {
                for (int j = 0; j < shapes.Length - i - 1; j++)
                {
                    if (shapes[j].Area > shapes[j + 1].Area)
                    {
                        Shape temp = shapes[j];
                        shapes[j] = shapes[j + 1];
                        shapes[j + 1] = temp;
                    }
                }
            }

            Console.WriteLine("\n--- Вiдсортований масив за площею ---");
            foreach (var s in shapes)
            {
                Console.WriteLine($"{s.GetType().Name} -> Площа: {s.Area:F2}");
            }

            Console.WriteLine("\n--- Pattern Matching ---");
            Shape[] patternArray = new Shape[] { shapes[0], shapes[2], shapes[4], new RegularPolygon("Сiрий", 6, 4) };
            foreach (var s in patternArray)
            {
                if (s is Circle c) Console.WriteLine($"Коло. Радiус: {c.Radius}");
                else if (s is Rectangle r) Console.WriteLine($"Прямокутник. Добуток сторiн (W*H): {r.Width * r.Height}");
                else if (s is Triangle t) Console.WriteLine($"Трикутник. Сторони: A={t.A}, B={t.B}, C={t.C}");
                else if (s is RegularPolygon rp) Console.WriteLine($"Правильний многокутник. Сторiн: {rp.Sides}, Площа: {rp.Area:F2}");
            }

            Console.WriteLine("\n--- Демонстрацiя принципiв LSP ---");
            ScaleShape(shapes[0], 2.0);
            PrintShapeCard(shapes[0]);
        }

        static void RunSelfWorkTask()
        {
            Console.WriteLine("=== САМОСТiЙНА РОБОТА: КЛАС CANVAS ===");

            Canvas canvas = new Canvas(30, 10);

            Circle circle = new Circle("Червоний", 3) { X = 5, Y = 2 };
            Rectangle rect = new Rectangle("Синiй", 5, 2) { X = 15, Y = 5 };
            Triangle tri = new Triangle("Жовтий", 3, 4, 5) { X = 25, Y = 3 };

            canvas.Add(circle);
            canvas.Add(rect);
            canvas.Add(tri);
            canvas.Add(new Circle("Зелений", 2) { X = 10, Y = 7 });

            Console.WriteLine("\n--- Початковий звiт фiгур на Canvas ---");
            canvas.PrintReport();

            Console.WriteLine("\n--- Вiзуалiзацiя Canvas (DrawAll) ---");
            canvas.DrawAll();

            Console.WriteLine("\n--- Звiт пiсля сортування за площею (SortByArea) ---");
            canvas.SortByArea();
            canvas.PrintReport();

            Console.WriteLine("\n--- Фiльтрацiя: Тiльки кола (GetByType<Circle>) ---");
            var allCircles = canvas.GetByType<Circle>();
            foreach (var c in allCircles)
            {
                Console.WriteLine($"Коло з радiусом {c.Radius} та кольором {c.Color}");
            }

            Console.WriteLine("\n--- Групування за кольором (GetColorGroups) ---");
            var groups = canvas.GetColorGroups();
            foreach (var group in groups)
            {
                Console.WriteLine($"Колiр '{group.Key}': Кiлькiсть фiгур = {group.Value.Count}");
            }

            Console.WriteLine("\n--- Масштабування всiх фiгур у 2 рази (ScaleAll) ---");
            canvas.ScaleAll(2.0);
            canvas.PrintReport();
        }

        static void ScaleShape(Shape s, double factor)
        {
            if (s is Circle c) c.Radius *= factor;
            else if (s is Rectangle r) { r.Width *= factor; r.Height *= factor; }
            else if (s is Triangle t) { t.A *= factor; t.B *= factor; t.C *= factor; }
        }

        static void PrintShapeCard(Shape s)
        {
            Console.WriteLine($"=== КАРТКА ФiГУРИ: {s.GetType().Name.ToUpper()} ===");
            s.PrintInfo();
            Console.Write(s.Draw(2));
        }
    }
}