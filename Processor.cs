using System;

namespace ComputerAssembly
{
    public class Processor : Component
    {
        private int _cores;
        private double _frequency;

        public Processor (string name, string manufacturer, int cores, double frequency) 
            : base (name, manufacturer)
        {
            if (cores > 0)
            {
                _cores = cores;
            }
            else
            {
                _cores = 1;
            }

            if (frequency > 0)
            {
                _frequency = frequency;
            }
            else
            {
                _frequency = 0.1;
            }
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}\nЯдер: {_cores}. Частота: {_frequency}";
        }
    }
}