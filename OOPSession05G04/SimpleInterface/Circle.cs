using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession05G04.SimpleInterface
{
    internal class Circle : IShape
    {
        public double Redius { get; set; }
         public Circle( double _Redius)
        {
            Redius = _Redius;
        }
        public override string ToString() => $"Circle With Redius={Redius}";

        public double Area() => Math.PI * Redius * Redius;


        public void Draw() => Console.WriteLine("Drawing A Circle");


        public double Perimeter() => 2 * Math.PI * Redius;
      
    }
}
