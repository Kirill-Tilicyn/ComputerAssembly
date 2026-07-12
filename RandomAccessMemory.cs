using System;

namespace ComputerAssembly
{
    public class RandomAccessMemory : Component
    {
        private int _capacityGB;
        private string _type;

        public RandomAccessMemory (string name, string manufacturer, int capacityGB, string type)
            : base (name, manufacturer)
        {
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
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}\nОбъем памяти, ГБ: {_capacityGB}. Тип: {_type}";
        }
    }
}