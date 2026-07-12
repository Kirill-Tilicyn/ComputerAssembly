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
            _type = type;
            _capacityGB = capacityGB;
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}\nТип: {_type}. Объем памяти, ГБ: {_capacityGB}";
        }
    }
}