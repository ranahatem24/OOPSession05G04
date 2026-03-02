using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession05G04.DefaultMethods
{
    internal interface IVehicle
    {
        //Signature
        string Model { get; }
        void Start();
        void Stop();
        void GetInfo()
        {
            Console.WriteLine($"Vehicle:{Model}");
        }
    }
}
