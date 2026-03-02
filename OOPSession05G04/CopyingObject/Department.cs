using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession05G04.CopyingObject
{
    internal class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
         public Department(int _Id, string _Name)
        {
            Id = _Id;
            Name = _Name;
        }
        public Department Clone() => new Department(Id, Name);
        public override string ToString()
        {
            return $"{Id}:{Name}";
        }
    }
}
