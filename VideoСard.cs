using System;

namespace ComputerAssembly
{
    public class VideoCard : Component
    {
        private int _memoryGB;
        private int _coreClockMHz;

        public VideoCard (string name, string manufacturer, int memoryGB, int coreClockMHz)
            : base (name, manufacturer)
        {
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

        public override string GetInfo()
        {
            return $"{base.GetInfo()}\nПамять, ГБ: {_memoryGB}. Частота ядра, МГц: {_coreClockMHz}";
        }
    }
}