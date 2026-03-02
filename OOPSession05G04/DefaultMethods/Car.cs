using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession05G04.DefaultMethods
{
    internal class Car : IVehicle
    {
        public Car(string _Model)
        {
            Model = _Model;
        }
        public string Model { get; }

        public void Start() => Console.WriteLine($"{Model} Started");

        public void GetInfo() => Console.WriteLine($"Car:{Model} Has 4 Wheels");
        public void Stop() => Console.WriteLine($"{Model} Stopped");

    }
}
