using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession05G04.ExplicictImplementation
{
    internal class Documentation:ILocalStorage,ICloudStorage
    {
        public string FileName { get; set; }
        public Documentation(string _FileName)
        {
            FileName = _FileName;
        }



        public void Save() => Console.WriteLine($"Saving:{FileName}");
        
        //Save File To Local Storage
        void ILocalStorage.Save() => Console.WriteLine($"Saving {FileName} To Local Disk");

        //Save File To Cloud Storage
        void ICloudStorage.Save()=> Console.WriteLine($"Saving {FileName} To Cloud");


    }
}
