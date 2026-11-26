using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using SyncArrayPartitioner.Core;

namespace SyncArrayPartitioner
{
    internal static class Program
    {
        private const int ElementCount = 1000;
        private const int WorkerThreads = 3;

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            // 1. Ініціалізація масиву з 1000 елементів випадковими числами від 1 до 10
            int[] fullArray = new int[ElementCount];
            for (int i = 0; i < fullArray.Length; i++)
            {
                fullArray[i] = Random.Shared.Next(1, 11);
            }

            List<int> evenList = new();
            List<int> oddList  = new();

            Console.WriteLine($"Створено масив fullArray на {fullArray.Length} елементів (значення 1..10).");
            Console.WriteLine($"Запуск обробки у {WorkerThreads} потоки...");

            // 2. Створення та запуск 3 робочих потоків
            var distributor = new ArrayDistributor(fullArray, evenList, oddList);
            Thread[] workers = new Thread[WorkerThreads];

            for (int t = 0; t < WorkerThreads; t++)
            {
                workers[t] = new Thread(distributor.RunWorker)
                {
                    Name = $"Worker-{t + 1}"
                };
                workers[t].Start();
            }

            // 3. Очікування завершення усіх 3 потоків
            foreach (Thread worker in workers)
            {
                worker.Join();
            }

            // 4. Виведення підсумкової статистики та списків
            Console.WriteLine("Обробку завершено.");
            Console.WriteLine($"Оброблено елементів: {distributor.ProcessedCount}");
            Console.WriteLine($"Парних (evenList):   {evenList.Count}");
            Console.WriteLine($"Непарних (oddList):  {oddList.Count}");
            Console.WriteLine($"Контрольна сума:     {evenList.Count + oddList.Count}");
            Console.WriteLine();

            DisplaySequence("Парні елементи (evenList):", evenList);
            Console.WriteLine();
            DisplaySequence("Непарні елементи (oddList):", oddList);
        }

        private static void DisplaySequence(string header, IReadOnlyList<int> items)
        {
            Console.WriteLine($"{header} [{items.Count} шт.]");
            Console.WriteLine(string.Join(", ", items));
        }
    }
}
