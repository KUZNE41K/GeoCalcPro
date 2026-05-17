using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using GeoCalcPro.Figures;

namespace GeoCalcPro.Storage
{
    // Класс для хранения фигур
    public class FigureStorage
    {
        private Figure[] _figures;
        private int _currentIndex;

        // Конструктор с фиксированным размером
        public FigureStorage(int size = 10)
        {
            _figures = new Figure[size];
            _currentIndex = 0;
        }

        // Добавление фигуры в первую свободную ячейку
        public bool AddFigure(Figure f)
        {
            if (_currentIndex >= _figures.Length)
            {
                Console.WriteLine("Ошибка: Хранилище заполнено! Нельзя добавить больше фигур.");
                return false;
            }

            _figures[_currentIndex] = f;
            _currentIndex++;
            Console.WriteLine("Фигура '{0}' успешно добавлена в хранилище.", f.Name);
            return true;
        }

        // Возвращает массив всех добавленных фигур (без null)
        public Figure[] GetAll()
        {
            // Создаём новый массив только с добавленными фигурами
            Figure[] result = new Figure[_currentIndex];
            for (int i = 0; i < _currentIndex; i++)
            {
                result[i] = _figures[i];
            }
            return result;
        }

        // Возвращает фигуру по индексу
        public Figure GetFigure(int index)
        {
            if (index >= 0 && index < _currentIndex)
            {
                return _figures[index];
            }
            return null;
        }

        // Возвращает количество добавленных фигур
        public int Count
        {
            get { return _currentIndex; }
        }

        // Проверка, заполнено ли хранилище
        public bool IsFull
        {
            get { return _currentIndex >= _figures.Length; }
        }

        // Подсчёт суммарной площади всех фигур
        public double GetTotalArea()
        {
            double total = 0;
            for (int i = 0; i < _currentIndex; i++)
            {
                if (_figures[i] != null)
                {
                    total += _figures[i].GetArea();
                }
            }
            return total;
        }
    }
}