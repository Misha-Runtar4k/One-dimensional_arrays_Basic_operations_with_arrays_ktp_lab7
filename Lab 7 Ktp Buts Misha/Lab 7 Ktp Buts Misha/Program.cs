using System;

namespace Lab_7
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введіть розмір масиву (20–500): ");
            int n = int.Parse(Console.ReadLine());

            if (n < 20 || n > 500)
            {
                Console.Write("Невірний розмір масиву написніть будь-яку клавішу для завершення");
                Console.ReadKey();
                return;
            }

            int[] myArray = new int[n];
            Random rand = new Random();

            for (int i = 0; i < n; i++)
                myArray[i] = rand.Next(-1000, 1001);

            Console.WriteLine($"Вивід масиву = {string.Join(", ", myArray)}");

            int Max = myArray.Max();// команда для найбільшого значення

            Console.WriteLine($"Найбільше значення = {Max}");

            int Min = myArray.Min();// команда для найбільшого значення

            Console.WriteLine($"Найменше значення = {Min}");

            Array.Reverse(myArray);// команда для зворотньго масиву

            Console.WriteLine($"масив у зворотньому порядку = {string.Join(", ", myArray)}");
        }
    }
}