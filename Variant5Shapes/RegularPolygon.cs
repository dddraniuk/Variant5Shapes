using System;

namespace Variant5Shapes
{
    public sealed class RegularPolygon : Shape
    {
        private int _sides;
        private double _sideLength;

        public int Sides
        {
            get => _sides;
            set => _sides = value >= 3 ? value : throw new ArgumentException("Кiлькiсть сторiн має бути >= 3!");
        }

        public double SideLength
        {
            get => _sideLength;
            set => _sideLength = value > 0 ? value : throw new ArgumentException("Довжина сторони має бути > 0!");
        }

        public RegularPolygon(string color, int sides, double sideLength) : base(color)
        {
            Sides = sides;
            SideLength = sideLength;
        }

        public override double Area => (Sides * SideLength * SideLength) / (4 * Math.Tan(Math.PI / Sides));
        public override double Perimeter => Sides * SideLength;

        public override string Draw(int scale)
        {
            return $"[Текстовий рисунок]: Правильний {Sides}-кутник iз довжиною сторони {SideLength} (Масштаб: {scale})\n";
        }
    }
}