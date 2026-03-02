using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession05G04.CopyingObject
{
    internal class Employee:ICloneable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Department Dept { get; set; }
        public Employee(int _Id, string _Name, Department _Department)
        {
            Id = _Id;
            Name = _Name;
            Dept = _Department;
        }
        public override string ToString()
        {
            return $"{Id}:{Name}:Departemnt:{Dept}";
        }

        public object Clone()
        {
            return new Employee(Id, Name, Dept.Clone());
        }
    }
}
