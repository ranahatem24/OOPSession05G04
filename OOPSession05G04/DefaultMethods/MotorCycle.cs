using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession05G04.DefaultMethods
{
    internal class MotorCycle:IVehicle
    {
        public MotorCycle(string _Model)
        {
            Model = _Model;
        }
        public string Model { get; }

        public void Start() => Console.WriteLine($"{Model} MotorCycle Started");


        public void Stop() => Console.WriteLine($"{Model} MotorCycle Stopped");
    }
}
