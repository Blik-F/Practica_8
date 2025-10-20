using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha_5
{
    internal class Program
    {
        public static int CalculateFactorial(int n)
        {
            int fact = 1;
            for (int i = 1; i <= n; i++)
            {
                fact *= i;
            }
            return fact;
        }
        static void Main()
        {
            Console.Write("Введите число n (0–20): ");
            string inp_num = Console.ReadLine();
            if (!int.TryParse(inp_num, out int num))
            {
                Console.WriteLine("Ошибка: введите корректное число.");
                return;
            }
            if (num < 0 || num > 20)
            {
                Console.WriteLine("Ошибка: число должно быть в диапазоне 0–20.");
                return;
            }
             int result = CalculateFactorial(num);
            Console.WriteLine($"Факториал {num}! = {result}");
        }
    }
}
