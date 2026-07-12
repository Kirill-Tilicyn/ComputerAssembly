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

        public void AddProcessor(string name, string manufacturer, int cores, double frequency)
        {

        }

        public void AddVideoCard(string name, string manufacturer, int memoryGB, int coreClockMHz)
        {

        }

        public void AddStorage(string name, string manufacturer, string type, int capacityGB)
        {

        }

        public void AddRandomAccessMemory(string name, string manufacturer, int capacityGB, string type)
        {

        }
    }
}