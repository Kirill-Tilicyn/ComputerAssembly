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
            _cores = cores;
            _frequency = frequency;
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()}\nЯдер: {_cores}. Частота: {_frequency}";
        }
    }
}