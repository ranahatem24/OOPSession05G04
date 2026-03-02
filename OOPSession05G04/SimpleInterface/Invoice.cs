using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession05G04.SimpleInterface
{
    internal class Invoice:IPrintable
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
         public Invoice(int _Id, decimal _Amount)
        {
            Id = _Id;
            Amount = _Amount;

        }

        public void PrintInfo() => Console.WriteLine($"Invoice:{Id}::Amount:{Amount}");
      
    }
}
