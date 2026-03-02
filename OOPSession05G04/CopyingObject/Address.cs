using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession05G04.CopyingObject
{
    internal class Address
    {
        public string City { get; set; }
        public string Country { get; set; }
        public Address(string _City, string _Country)
        {
            City = _City;
            Country = _Country;
        }
        public override string ToString()
        {
            return $"{City}-{Country}";
        }
        public Address Clone()
        {
            return new Address(City, Country);
        }
    }
}
