using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GeoCalcPro.Figures
{
    // Класс Круг
    public class Circle : Figure
    {
        private double radius;

        public double Radius
        {
            get { return radius; }
            set { radius = value; }
        }

        public Circle(string name, string color, double radius) : base(name, color)
        {
            this.radius = radius;
        }

        public override double GetArea()
        {
            return Math.PI * radius * radius;
        }

        public override double GetPerimeter()
        {
            return 2 * Math.PI * radius;
        }

        public override string GetInfo()
        {
            return string.Format("Круг: {0}, Цвет: {1}, Радиус: {2:F2}, Площадь: {3:F2}, Периметр: {4:F2}",
                Name, Color, radius, GetArea(), GetPerimeter());
        }
    }
}
