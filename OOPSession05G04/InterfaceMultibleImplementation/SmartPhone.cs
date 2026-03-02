using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession05G04.InterfaceMultibleImplementation
{
    internal class SmartPhone:IPhone,ICamera,IMediaPlayer
    {
        public string Model { get; set; }
        public SmartPhone(string _Model)
        {
            Model = _Model;
        }
        //Call(Number)
        public void Call(string Number) => Console.WriteLine($"Calling:{Number}");

        //SendSMS(Number,Message)
        public void SendSMS(string Number, string Message) =>
            Console.WriteLine($"Send Message:{Message} to Number:{Number}");


        //TakePhoto()
        public void TakePhoto() => Console.WriteLine("Taking A Photo");


        //RecordVideo()
        public void RecordVideo() => Console.WriteLine("Recoding A Video");

        //PlayMusic(file)
        public void PlayMusic(string File) => Console.WriteLine($"Playing Music:{File}");
       
        //PlayVideo(file)
        public void PlayVideo(string File)=> Console.WriteLine($"Playing Music:{File}");









    }
}
