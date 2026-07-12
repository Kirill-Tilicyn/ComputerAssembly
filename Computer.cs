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

        public void AddProcessor()
        {

        }

        public void AddVideoCard()
        {

        }

        public void AddStorage()
        {

        }

        public void AddRandomAccessMemory()
        {

        }
    }
}