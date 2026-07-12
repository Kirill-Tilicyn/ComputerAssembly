using System;

namespace ComputerAssembly
{
    public class Processor : Component
    {
        public int _cores;
        public double _frequency;

        public Processor (string name, string manufacturer, int cores, double frequency) 
            : base (name, manufacturer)
        {
            _cores = cores;
            _frequency = frequency;
        }
    }
}