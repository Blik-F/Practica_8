using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha_1
{
    internal class Program
    {

        public static double CalculatePerimeter(double dlin, double shir)
        {
            return 2 * (dlin + shir);
        }
        static void Main()
        {
            Console.Write("Введите длину прямоугольника: ");
            string inp_dlin = Console.ReadLine();
            if (!double.TryParse(inp_dlin, out double dlin))
            {
                Console.WriteLine("Ошибка: введите корректное число.");
                return;
            }
            Console.Write("Введите ширину прямоугольника: ");
            string input_width = Console.ReadLine();
            if (!double.TryParse(input_width, out double shir))
            {
                Console.WriteLine("Ошибка: введите корректное число.");
                return;
            }
            if (dlin <= 0 || shir <= 0)
            {
                Console.WriteLine("Ошибка: длина и ширина должны быть положительными.");
                return;
            }
            double perim = CalculatePerimeter(dlin, shir);
            Console.WriteLine($"Периметр прямоугольника: {perim:F2}");
        }
    }
}
