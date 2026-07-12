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

            _card = new VideoCard(string name, string manufacturer, int memoryGB, int coreClockMHz);
            return true;
        }

        public void AddStorage(string name, string manufacturer, string type, int capacityGB)
        {

        }

        public void AddRandomAccessMemory(string name, string manufacturer, int capacityGB, string type)
        {

        }
    }
}