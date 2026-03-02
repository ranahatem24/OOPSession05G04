using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession05G04.InterfaceMultibleImplementation
{
    internal interface IPhone
    {
        void Call(string Number);
        void SendSMS(string Number, string Message);
    }
}
