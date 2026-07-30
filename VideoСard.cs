using System;

namespace ComputerAssembly
{
    public class VideoCard
    {
        private string _name;
        private string _manufacturer;
        private int _memoryGB;
        private int _coreClockMHz;

        public VideoCard (string name, string manufacturer, int memoryGB, int coreClockMHz)
        {
            if (string.IsNullOrEmpty(name))
            {
                _name = "Неизвестная видеокарта";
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

            if (memoryGB > 0)
            {
                _memoryGB = memoryGB;
            }
            else
            {
                _memoryGB = 8;
            }

            if (coreClockMHz > 0)
            {
                _coreClockMHz = coreClockMHz;
            }
            else
            {
                _coreClockMHz = 100;
            }    
        }

        public string GetInfo()
        {
            return $"Название: {_name}. Производитель: {_manufacturer}. Память, ГБ: {_memoryGB}. Частота ядра, МГц: {_coreClockMHz}";
        }
    }
}