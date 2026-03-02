using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession05G04.CopyingObject
{
    internal class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public Address Address { get; set; }
        public Person(string _Name, int _Age, Address _Address)
        {
            Name = _Name;
            Age = _Age;
            Address = _Address;
        }
        public override string ToString()
        {
            return $"{Name}:{Age}:{Address}";
        }
        public Person SahllowCopy()
        {
            return (Person)this.MemberwiseClone();
        }
        public Person DeepCopy()
        {
            return new Person(Name, Age, Address.Clone());
        }
    }
}
