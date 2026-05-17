using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using GeoCalcPro.Interfaces;
namespace GeoCalcPro.Figures
{
    // Абстрактный базовый класс Figure
    public abstract class Figure : ICostable
    {
        // Свойства
        public string Color { get; set; }
        public string Name { get; set; }

        // Конструктор
        public Figure(string name, string color)
        {
            Name = name;
            Color = color;
        }

        // Абстрактный метод получения площади
        public abstract double GetArea();

        // Абстрактный метод получения периметра
        public abstract double GetPerimeter();

        // Виртуальный метод получения информации о фигуре
        public virtual string GetInfo()
        {
            return string.Format("Фигура: {0}, Цвет: {1}, Площадь: {2:F2}, Периметр: {3:F2}",
                Name, Color, GetArea(), GetPerimeter());
        }

        // ========== ПЕРЕГРУЗКА ОПЕРАТОРОВ ==========

        // Оператор > сравнивает площади фигур
        public static bool operator >(Figure a, Figure b)
        {
            if (a == null || b == null)
                return false;
            return a.GetArea() > b.GetArea();
        }

        // Оператор < сравнивает площади фигур

        public static bool operator <(Figure a, Figure b)
        {
            if (a == null || b == null)
                return false;
            return a.GetArea() < b.GetArea();
        }

        // Оператор + складывает периметры фигур
        public static double operator +(Figure a, Figure b)
        {
            if (a == null || b == null)
                return 0;
            return a.GetPerimeter() + b.GetPerimeter();
        }

        // Оператор == проверяет равенство площадей (с точностью до 0.01)
        public static bool operator ==(Figure a, Figure b)
        {
            if (ReferenceEquals(a, null) && ReferenceEquals(b, null))
                return true;
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null))
                return false;
            return Math.Abs(a.GetArea() - b.GetArea()) < 0.01;
        }

        // Оператор != (обязателен при перегрузке ==)
        public static bool operator !=(Figure a, Figure b)
        {
            return !(a == b);
        }

        // Переопределение Equals (рекомендуется при перегрузке ==)
        public override bool Equals(object obj)
        {
            Figure other = obj as Figure;
            if (other == null)
                return false;
            return this == other;
        }

        // Переопределение GetHashCode (рекомендуется при перегрузке ==)
        public override int GetHashCode()
        {
            return GetArea().GetHashCode();
        }

        public double CalculateMaterialCost(double pricePerUnit)
        {
            return GetArea() * pricePerUnit;
        }
    }
}
