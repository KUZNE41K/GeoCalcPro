using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoCalcPro.Figures
{
    // Класс Прямоугольник
    public class Rectangle : Figure
    {
        private double width;
        private double height;

        public double Width
        {
            get { return width; }
            set { width = value; }
        }

        public double Height
        {
            get { return height; }
            set { height = value; }
        }

        public Rectangle(string name, string color, double width, double height) : base(name, color)
        {
            this.width = width;
            this.height = height;
        }

        public override double GetArea()
        {
            return width * height;
        }

        public override double GetPerimeter()
        {
            return 2 * (width + height);
        }

        public override string GetInfo()
        {
            return string.Format("Прямоугольник: {0}, Цвет: {1}, Ширина: {2:F2}, Высота: {3:F2}, Площадь: {4:F2}, Периметр: {5:F2}",
                Name, Color, width, height, GetArea(), GetPerimeter());
        }
    }
}
