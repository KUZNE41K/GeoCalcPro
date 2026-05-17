using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GeoCalcPro.Figures
{

    // Класс Треугольник
    public class Triangle : Figure
    {
        private double a;
        private double b;
        private double c;

        public double A
        {
            get { return a; }
            set { a = value; }
        }

        public double B
        {
            get { return b; }
            set { b = value; }
        }

        public double C
        {
            get { return c; }
            set { c = value; }
        }

        public Triangle(string name, string color, double a, double b, double c) : base(name, color)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        // Проверка, существует ли треугольник с такими сторонами
        public bool IsValid()
        {
            return (a + b > c) && (a + c > b) && (b + c > a);
        }

        public override double GetArea()
        {
            // Формула Герона
            double p = GetPerimeter() / 2; // Полупериметр
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        }

        public override double GetPerimeter()
        {
            return a + b + c;
        }

        public override string GetInfo()
        {
            string validStatus = IsValid() ? "Существует" : "НЕ СУЩЕСТВУЕТ!";
            return string.Format("Треугольник: {0}, Цвет: {1}, Стороны: {2:F2}, {3:F2}, {4:F2}, {5}, Площадь: {6:F2}, Периметр: {7:F2}",
                Name, Color, a, b, c, validStatus, GetArea(), GetPerimeter());
        }
    }
}