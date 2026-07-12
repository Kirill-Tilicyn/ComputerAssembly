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
            _memoryGB = memoryGB;
            _coreClockMHz = coreClockMHz;
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}\nПамять, ГБ: {_memoryGB}. Частота ядра, МГц: {_coreClockMHz}";
        }
    }
}