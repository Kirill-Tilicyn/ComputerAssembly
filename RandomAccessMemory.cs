using System;

namespace ComputerAssembly
{
    public class RandomAccessMemory
    {
        private string _name;
        private string _manufacturer;
        private int _capacityGB;
        private string _type;

        public RandomAccessMemory (string name, string manufacturer, int capacityGB, string type)
        {
            if (string.IsNullOrEmpty(name))
            {
                _name = "Неизвестное название компонента";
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

            if (capacityGB > 0)
            {
                _capacityGB = capacityGB;
            }
            else
            {
                _capacityGB = 4;
            }

            if (string.IsNullOrEmpty (type))
            {
                _type = "DDR4";
            }
            else
            {
                _type = type;
            }
        }

        public string GetInfo()
        {
            return $"Название: {_name}. Производитель: {_manufacturer}. Объем памяти, ГБ: {_capacityGB}. Тип: {_type}";
        }
    }
}