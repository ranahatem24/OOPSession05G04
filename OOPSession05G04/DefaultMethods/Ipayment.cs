using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession05G04.DefaultMethods
{
    //V01
    internal interface Ipayment
    {
        void ProcessPayment();
        public void Refound()
        {
            Console.WriteLine("Feature Is Not Supported By This Provider Yet");
        }
    }
    //interface IPaymentV02:Ipayment
    //{
    //    void Refund();
    //}
}
