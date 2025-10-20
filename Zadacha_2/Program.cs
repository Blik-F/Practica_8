using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha_2
{
    internal class Program
    {
    public static bool IsStringLongEnough(string str, int mindlin)
        {
            return str.Length >= mindlin;
        }
        static void Main()
        {
            Console.Write("Введите строку: ");
            string vvod = Console.ReadLine();
            if (string.IsNullOrEmpty(vvod))
            {
                Console.WriteLine("Ошибка: строка пуста или null.");
                return;
            }
            Console.Write("Введите минимальную длину: ");
            string min_dlina_input = Console.ReadLine();
            if (!int.TryParse(min_dlina_input, out int min_dlin) || min_dlin <= 0)
            {
                Console.WriteLine("Ошибка: введите корректную длину.");
                return;
            }
            bool exit = IsStringLongEnough(vvod, min_dlin);
            if (exit)
            {
                Console.WriteLine($"Строка '{vvod}' достаточно длинная.");
            }
            else
            {
                Console.WriteLine($"Строка '{vvod}' слишком короткая.");
            }
        }
    }
}
