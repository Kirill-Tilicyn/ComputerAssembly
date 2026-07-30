using System;

namespace ComputerAssembly
{
    public class Processor
    {
        private string _name;
        private string _manufacturer;
        private int _cores;
        private double _frequency;

        public Processor (string name, string manufacturer, int cores, double frequency) 
        {
            if (string.IsNullOrEmpty(name))
            {
                _name = "Неизвестный процессор";
            }
            else
            {
                _name = name;
            }

            if (string.IsNullOrEmpty(manufacturer))
            {
                _manufacturer = "Неизвестный производитель";
            }
            else
            {
                _manufacturer = manufacturer;
            }

            if (cores > 0)
            {
                _cores = cores;
            }
            else
            {
                _cores = 1;
            }

            if (frequency > 0)
            {
                _frequency = frequency;
            }
            else
            {
                _frequency = 0.1;
            }
        }

        public string GetInfo()
        {
            return $"Название: {_name}. Производитель: {_manufacturer}. Ядер: {_cores}. Частота: {_frequency}";
        }
    }
}