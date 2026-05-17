using System;
using GeoCalcPro.Figures;
using GeoCalcPro.Storage;

namespace GeoCalcPro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("       GeoCalc Pro - Калькулятор участков");
            Console.WriteLine("========================================\n");

            FigureStorage storage = new FigureStorage(10);

            bool exit = false;
            while (!exit)
            {
                ShowMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddFigure(storage);
                        break;
                    case "2":
                        ShowAllFigures(storage);
                        break;
                    case "3":
                        CompareFigures(storage);
                        break;
                    case "4":
                        CalculateMaterialCosts(storage);
                        break;
                    case "5":
                        ShowTotalArea(storage);
                        break;
                    case "0":
                        exit = true;
                        Console.WriteLine("До свидания!");
                        break;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }

                Console.WriteLine();
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("========== МЕНЮ ==========");
            Console.WriteLine("1. Добавить фигуру");
            Console.WriteLine("2. Показать все фигуры");
            Console.WriteLine("3. Сравнить две фигуры");
            Console.WriteLine("4. Рассчитать стоимость материалов");
            Console.WriteLine("5. Показать общую площадь всех фигур");
            Console.WriteLine("0. Выход");
            Console.Write("Ваш выбор: ");
        }

        static void AddFigure(FigureStorage storage)
        {
            if (storage.IsFull)
            {
                Console.WriteLine("Хранилище заполнено! Нельзя добавить больше фигур.");
                return;
            }

            Console.WriteLine("\n--- Добавление фигуры ---");
            Console.WriteLine("Выберите тип фигуры:");
            Console.WriteLine("1. Круг");
            Console.WriteLine("2. Прямоугольник");
            Console.WriteLine("3. Треугольник");
            Console.Write("Ваш выбор: ");
            string typeChoice = Console.ReadLine();

            Console.Write("Введите название фигуры: ");
            string name = Console.ReadLine();

            Console.Write("Введите цвет фигуры: ");
            string color = Console.ReadLine();

            try
            {
                switch (typeChoice)
                {
                    case "1":
                        // Круг
                        Console.Write("Введите радиус: ");
                        double radius = double.Parse(Console.ReadLine());
                        Circle circle = new Circle(name, color, radius);
                        storage.AddFigure(circle);
                        break;

                    case "2":
                        // Прямоугольник
                        Console.Write("Введите ширину: ");
                        double width = double.Parse(Console.ReadLine());
                        Console.Write("Введите высоту: ");
                        double height = double.Parse(Console.ReadLine());
                        Rectangle rectangle = new Rectangle(name, color, width, height);
                        storage.AddFigure(rectangle);
                        break;

                    case "3":
                        // Треугольник
                        Console.Write("Введите сторону A: ");
                        double a = double.Parse(Console.ReadLine());
                        Console.Write("Введите сторону B: ");
                        double b = double.Parse(Console.ReadLine());
                        Console.Write("Введите сторону C: ");
                        double c = double.Parse(Console.ReadLine());
                        Triangle triangle = new Triangle(name, color, a, b, c);

                        if (!triangle.IsValid())
                        {
                            Console.WriteLine("Предупреждение: Треугольник с такими сторонами не существует!");
                        }
                        storage.AddFigure(triangle);
                        break;

                    default:
                        Console.WriteLine("Неверный тип фигуры.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при вводе данных: " + ex.Message);
            }
        }

        static void ShowAllFigures(FigureStorage storage)
        {
            Figure[] figures = storage.GetAll();

            if (figures.Length == 0)
            {
                Console.WriteLine("Фигур пока нет. Добавьте хотя бы одну фигуру.");
                return;
            }

            Console.WriteLine("\n--- Список всех фигур ---");
            for (int i = 0; i < figures.Length; i++)
            {
                Console.WriteLine("{0}. {1}", i + 1, figures[i].GetInfo());
            }
        }

        static void CompareFigures(FigureStorage storage)
        {
            if (storage.Count < 2)
            {
                Console.WriteLine("Недостаточно фигур для сравнения. Нужно минимум 2 фигуры.");
                return;
            }

            ShowAllFigures(storage);

            Console.Write("\nВведите номер первой фигуры: ");
            int index1 = int.Parse(Console.ReadLine()) - 1;

            Console.Write("Введите номер второй фигуры: ");
            int index2 = int.Parse(Console.ReadLine()) - 1;

            Figure figure1 = storage.GetFigure(index1);
            Figure figure2 = storage.GetFigure(index2);

            if (figure1 == null || figure2 == null)
            {
                Console.WriteLine("Неверные индексы фигур.");
                return;
            }

            Console.WriteLine("\n--- Результат сравнения ---");
            Console.WriteLine("Фигура 1: " + figure1.GetInfo());
            Console.WriteLine("Фигура 2: " + figure2.GetInfo());
            Console.WriteLine("Площадь 1: {0:F2}", figure1.GetArea());
            Console.WriteLine("Площадь 2: {0:F2}", figure2.GetArea());

            if (figure1 > figure2)
            {
                Console.WriteLine("Результат: Фигура '{0}' БОЛЬШЕ фигуры '{1}'", figure1.Name, figure2.Name);
            }
            else if (figure1 < figure2)
            {
                Console.WriteLine("Результат: Фигура '{0}' МЕНЬШЕ фигуры '{1}'", figure1.Name, figure2.Name);
            }
            else
            {
                Console.WriteLine("Результат: Площади фигур РАВНЫ (с точностью до 0.01)");
            }

            Console.WriteLine("Сумма периметров: {0:F2}", figure1 + figure2);
        }

        static void CalculateMaterialCosts(FigureStorage storage)
        {
            Figure[] figures = storage.GetAll();

            if (figures.Length == 0)
            {
                Console.WriteLine("Фигур пока нет. Добавьте хотя бы одну фигуру.");
                return;
            }

            Console.Write("\nВведите стоимость материалов за 1 кв.м. (руб): ");
            double price;
            if (!double.TryParse(Console.ReadLine(), out price))
            {
                Console.WriteLine("Неверный ввод цены.");
                return;
            }

            Console.WriteLine("\n--- Стоимость материалов ---");
            double totalCost = 0;

            for (int i = 0; i < figures.Length; i++)
            {
                double cost = figures[i].CalculateMaterialCost(price);
                totalCost += cost;
                Console.WriteLine("{0}. {1} - Стоимость: {2:F2} руб.",
                    i + 1, figures[i].Name, cost);
            }

            Console.WriteLine("\nОбщая стоимость всех материалов: {0:F2} руб.", totalCost);
        }

        static void ShowTotalArea(FigureStorage storage)
        {
            double totalArea = storage.GetTotalArea();
            Console.WriteLine("\nОбщая площадь всех фигур на участке: {0:F2} кв.м.", totalArea);
        }
    }
}