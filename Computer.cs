using System;

namespace ComputerAssembly
{
    public class Computer
    {
        private string _name;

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
        }
    }
}