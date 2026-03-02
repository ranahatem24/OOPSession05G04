using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession05G04.SimpleInterface
{
    internal class Rectangle : IShape
    {
        public Rectangle( double _Width, double _Height)
        {
            Width = _Width;
            Height = _Height;
        }

        public override string ToString() => $"Rectangle With {Height}*{Width}";
        
        public double Width { get; set; }
        public double Height{ get; set; }
        public double Area() => Width * Height;

        public void Draw() => Console.WriteLine("Drawing A Rectangle");


        public double Perimeter() => 2 * (Width + Height);
       
    }
}
