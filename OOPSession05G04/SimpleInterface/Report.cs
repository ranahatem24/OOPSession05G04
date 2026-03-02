using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession05G04.SimpleInterface
{
    internal class Report : IPrintable
    {
         public string Title { get; set; }
         public DateTime Date {get;set;}
         public Report( string _Title, DateTime _Date)
        {
            Title = _Title;
            Date = _Date;

        }
        public void PrintInfo() => Console.WriteLine($"Report:{Title}-Date:{Date}");
       
    }
}
