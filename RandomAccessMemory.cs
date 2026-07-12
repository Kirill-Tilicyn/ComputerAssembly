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
            _capacityGB = capacityGB;
            _type = type;
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}\nОбъем памяти, ГБ: {_capacityGB}. Тип: {_type}";
        }
    }
}