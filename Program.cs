using System;
using System.Collections.Generic;

namespace ComputerAssembly
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            bool hasActionCompleted = false;
            
            AssemblyService assemblyService = new AssemblyService("Сервис 1");

            hasActionCompleted = assemblyService.AddComputer("Крутой комп");

            foreach (Computer computer in assemblyService.GetComputers())
            {
                Console.WriteLine(computer.GetName());
            }

            Computer computer1 = assemblyService.GetComputers()[0];

            bool result1 = computer1.AddProcessor("Core i5-12400", "Intel", 6, 2.5);
            bool result2 = computer1.AddProcessor("Ryzen 5 5600X", "AMD", 6, 3.5);
            bool result3 = computer1.AddVideoCard("GeForce RTX 3060", "NVIDIA", 12, 1320);
            bool result4 = computer1.AddStorage("970 EVO Plus", "Samsung", "NVMe", 1000);
            bool result5 = computer1.AddRandomAccessMemory("Fury Beast", "Kingston", 16, "DDR4");
            bool result6 = computer1.AddVideoCard("Radeon RX 6700 XT", "AMD", 12, 2424);

            Console.WriteLine($"Процессор добавлен: {result1}");
            Console.WriteLine($"Второй процессор добавлен: {result2}");
            Console.WriteLine($"Видеокарта добавлена: {result3}");
            Console.WriteLine($"Накопитель добавлен: {result4}");
            Console.WriteLine($"Оперативная память добавлена: {result5}");
            Console.WriteLine($"Вторая видеокарта добавлена: {result6}");

            Console.WriteLine();
            computer1.PrintAllComponents();
        }
    }
}