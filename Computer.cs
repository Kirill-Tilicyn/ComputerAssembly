using System;

namespace ComputerAssembly
{
    public class Computer
    {
        private string _name;
        private Processor _processor;
        private VideoCard _card;
        private Storage _storage;
        private RandomAccessMemory _randomAccessMemory;

        public Computer(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                _name = "Неизвестный компьютер";
            }
            else
            {
                _name = name;
            }

            _processor = null;
            _card = null;
            _storage = null;
            _randomAccessMemory = null;
        }

        public string GetName()
        {
            return _name;
        }

        public bool AddProcessor(string name, string manufacturer, int cores, double frequency)
        {
            if (_processor != null)
            {
                return false;
            }

            _processor = new Processor(name, manufacturer, cores, frequency);
            return true;
        }

        public bool AddVideoCard(string name, string manufacturer, int memoryGB, int coreClockMHz)
        {
            if (_card != null)
            {
                return false;
            }

            _card = new VideoCard(name, manufacturer, memoryGB, coreClockMHz);
            return true;
        }

        public bool AddStorage(string name, string manufacturer, string type, int capacityGB)
        {
            if (_storage != null)
            {
                return false;
            }

            _storage = new Storage(name, manufacturer, type, capacityGB);
            return true;
        }

        public bool AddRandomAccessMemory(string name, string manufacturer, int capacityGB, string type)
        {
            if (_randomAccessMemory != null)
            {
                return false;
            }

            _randomAccessMemory = new RandomAccessMemory(name, manufacturer, capacityGB, type);
            return true;
        }

        public void PrintAllComponents()
        {
            Console.WriteLine($"Название компьютера: {GetName()}");

            if (_processor != null)
            {
                Console.WriteLine(_processor.GetInfo());
            }
            else
            {
                Console.WriteLine("Процессор: не установлен");
            }

            if (_card != null)
            {
                Console.WriteLine(_card.GetInfo());
            }
            else
            {
                Console.WriteLine("Видеокарта: не установлена");
            }

            if (_randomAccessMemory != null)
            {
                Console.WriteLine(_randomAccessMemory.GetInfo());
            }
            else
            {
                Console.WriteLine("Оперативная память: не установлена");
            }

            if (_storage != null)
            {
                Console.WriteLine(_storage.GetInfo());
            }
            else
            {
                Console.WriteLine("Накопитель: не установлен");
            }
        }
    }
}