using System;
using System.Collections.Generic;

namespace ComputerAssembly
{
    public class AssemblyService
    {
        private string _name;
        private List<Computer> _computers;

        public AssemblyService(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                _name = "Мастер сервис";
            }
            else
            {
                _name = name;
            }

            _computers = new List<Computer>();
        }

        public List<Computer> GetComputers()
        {
            return _computers;
        }

        public bool AddComputer(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }
            
            _computers.Add(new Computer(name));
            return true;
        }
    }
}