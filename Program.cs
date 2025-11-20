using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lub7
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // текстова інформація
            Console.WriteLine("Лабораторна робота №7\nТема роботи: Одновимірні масиви. Базові операції з масивами.\n");
            Console.WriteLine("Варіант №32\nДано масив розміру N. Переставити його елементи в зворотному. Порядку та знайти найбільше значення.");
            Console.WriteLine("\nВиконав студент БІП1-25\nФризько Денис\n");
            Console.WriteLine("------------ -------------- --------------\n");

            while (true) // цикл while (true) виконується весь час до команди break
            {
                int N = 0;

                try
                {
                    Console.Write("Введіть розмір масиву (значення 20 - 500): ");
                    N = Convert.ToInt32(Console.ReadLine());
                }
                catch // перевірка чи є помилка
                {
                    Console.Write("Помилка: введено неправильне значення\n\n");
                    continue;
                }

                if (N >= 20 && N <= 500)
                {
                    Console.Write($"\nСтворюємо масив розміром: {N} елементів");
                }
                else
                {
                    Console.Write("Помилка: введене значення діпазону виходить за межі 20 - 500)\n\n");
                    continue;
                }

                // оголошуємо масив розміру який задано через консоль
                int[] numbers = new int[N];

                // оголошуємо генератор випадкових чисел
                Random rnd = new Random();

                // цикл по масиву
                for (int i = 0; i < N; i++)
                {
                    numbers[i] = rnd.Next(-250, 251); // 251 - верхня границя не входить
                }

                // виведення масиву
                Console.WriteLine("\n\nПочатковий масив: ");
                foreach (int item in numbers)
                Console.Write(item + " ");

                // Інвертуємо масив "numbers"
                Array.Reverse(numbers);
                Console.WriteLine("\n\nІнвертований масив: ");
                foreach (int item in numbers)
                Console.Write(item + " ");

                // Метод Max() повертає максимальне значення з масиву
                int maxNumber = numbers.Max();
                Console.WriteLine($"\n\nНайбільше значення у масиві: {maxNumber}");

                break;

            }
        }
    }
}