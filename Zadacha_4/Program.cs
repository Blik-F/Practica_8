using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha_4
{
    internal class Program
    {
        public static bool SplitIntoWords(string input, out string first_word, out int chislo)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                first_word = "";
                chislo = 0;
                return false;
            }
            string[] words = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            first_word = words[0];
            chislo = words.Length;
            return true;
        }
        static void Main()
        {
            Console.Write("Введите строку: ");
            string input = Console.ReadLine();
            string firstWord;
            int words;
            if (!SplitIntoWords(input, out firstWord, out words))
            {
                Console.WriteLine("Ошибка: строка пуста или содержит только пробелы.");
                return;
            }
            Console.WriteLine($"Первое слово: {firstWord}");
            Console.WriteLine($"Количество слов: {words}");
        }
    }
}

