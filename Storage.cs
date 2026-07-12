using System;

namespace ComputerAssembly
{
    public class Storage : Component
    {
        private string _type;
        private int _capacityGB;

        public Storage (string name, string manufacturer, string type, int capacityGB)
            : base (name, manufacturer)
        {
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

        public override string GetInfo()
        {
            return $"{base.GetInfo()}\nТип: {_type}. Объем памяти, ГБ: {_capacityGB}";
        }
    }
}