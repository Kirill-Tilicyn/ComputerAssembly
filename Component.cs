using System;

namespace ComputerAssembly
{
    public class Component
    {
        protected string _name;
        protected string _manufacturer;

        public Component(string name, string manufacturer)
        {
            if (string.IsNullOrEmpty(name))
            {
                _name = "Неизвестный компонент";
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
        }

        public virtual string GetInfo()
        {
            return $"Название: {_name}. Производитель: {_manufacturer}";
        }
    }
}