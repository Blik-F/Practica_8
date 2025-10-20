using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha_3
{
    internal class Program
    {

        public static void IncreaseNumber(ref int num, int yvel)
        {
            num += yvel;
        }
        static void Main()
        {
            Console.Write("Введите число: ");
            string number_input = Console.ReadLine();
            if (!int.TryParse(number_input, out int number))
            {
                Console.WriteLine("Ошибка: введите корректное число.");
                return;
            }
            Console.Write("Введите величину увеличения: ");
            string uvelich_input = Console.ReadLine();
            if (!int.TryParse(uvelich_input, out int uvelich))
            {
                Console.WriteLine("Ошибка: введите корректное число.");
                return;
            }
            if (uvelich < 0)
            {
                Console.WriteLine("Ошибка: величина увеличения должна быть неотрицательной.");
                return;
            }
            Console.WriteLine($"До увеличения: {number}");
            IncreaseNumber(ref number, uvelich);
            Console.WriteLine($"После увеличения: {number}");
        }
    }
}
