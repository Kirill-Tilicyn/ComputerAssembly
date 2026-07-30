using System;

namespace ComputerAssembly
{
    public class Storage
    {
        private string _name;
        private string _manufacturer;
        private string _type;
        private int _capacityGB;

        public Storage (string name, string manufacturer, string type, int capacityGB)
        {
            if (string.IsNullOrEmpty(name))
            {
                _name = "Неизвестная оперативная память";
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

            if (string.IsNullOrEmpty(name))
            {
                _type = "SSD";
            }
            else
            {
                _type = name;
            }

            if (capacityGB > 0)
            {
                _capacityGB = capacityGB;
            }
            else
            {
                _capacityGB = 500;
            }
        }

        public string GetInfo()
        {
            return $"Название: {_name}. Производитель: {_manufacturer}. Тип: {_type}. Объем памяти, ГБ: {_capacityGB}";
        }
    }
}