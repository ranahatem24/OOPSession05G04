using System.Text;
using OOPSession05G04.CopyingObject;
using OOPSession05G04.DefaultMethods;
using OOPSession05G04.ExplicictImplementation;
using OOPSession05G04.InterfaceMultibleImplementation;
using OOPSession05G04.SimpleInterface;

namespace OOPSession05G04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Simple Interface
            #region Example 01
            //Invoice invoice = new Invoice(10, 50m);
            //Report report = new Report("Report01", new DateTime(2026, 3, 2));
            //invoice.PrintInfo();
            //report.PrintInfo();
            #endregion
            #region Example 02
            //Circle circle = new Circle(5);
            //Rectangle rectangle = new Rectangle(4, 10);
            //Console.WriteLine(circle.Area());
            //Console.WriteLine(rectangle.Area());

            //circle.Draw();
            //rectangle.Draw();

            //Console.WriteLine(circle.Perimeter());
            //Console.WriteLine(rectangle.Perimeter());
            #endregion
            #endregion
            #region Interface Polymorphism
            // shape01 = new IShape();//Invalid

            //Reference From Interface Can Refer To Object  From Implement Interface
            //IShape shape01 = new Circle(5);
            //IShape shape02 = new Rectangle(10, 5);
            //------------------------------


            #region Example 01
            //            IShape[] Shapes = new IShape[]
            //{
            //new Circle(5),
            //new Rectangle(10,20),
            //new Circle(10)
            //};
            //double TotalArea = 0;
            //foreach (var Shape in Shapes)
            //{
            //    double Area = Shape.Area();
            //    TotalArea += Area;
            //    Console.WriteLine($"{Shape.GetType().Name} With Area={Area}");
            //}
            //Console.WriteLine($"Total Area Of Shapes={TotalArea}"); 
            #endregion
            #region Example 02
            //foreach (var Shape in Shapes)
            //{
            //    PrintShapeInfo(Shape);
            //}
            #endregion

            #endregion
            #region InterfaceMultibleImplementation
            //SmartPhone phone = new SmartPhone("Iphone 15");
            //Console.WriteLine("Act As A Phone");
            //phone.Call("123456");
            //phone.SendSMS("123456", "Hi");
            //Console.WriteLine("Act As A Camera");
            //phone.TakePhoto();
            //phone.RecordVideo();
            //Console.WriteLine("Act As A Media Player");
            //phone.PlayMusic("song.mp3");
            //phone.PlayVideo("Movie.Mp4");
            #endregion
            #region Explicict Implementation
            //Documentation documentation = new Documentation("Report.Pdf");
            //documentation.Save();
            //((ILocalStorage)documentation).Save();
            //((ICloudStorage)documentation).Save();

            //ILocalStorage local = documentation;
            //ICloudStorage cloud = documentation;
            //local.Save();
            //cloud.Save();
            #endregion
            #region Default Methods
            //Car car = new Car("BYD");
            //MotorCycle motor = new MotorCycle("Test");
            //car.Start();
            //car.Stop();
            //IVehicle vehicle01 = car;
            //vehicle01.GetInfo();
            //car.GetInfo();
            #endregion
            #region CopyingObjects
            #region Base Part
            //Person Person01 = new Person("Rana", 30, new Address("Cairo", "Egypt"));
            //Person Person02 = Person01;//Both Variables Refer To The Same Object
            //Console.WriteLine($"Person01:{Person01}");
            //Console.WriteLine($"Person02:{Person02}");
            //Console.WriteLine("After Changing");
            //Person02.Name = "Sara";
            //Console.WriteLine($"Person01:{Person01}");
            //Console.WriteLine($"Person02:{Person02}");
            #endregion
            #region Shallow Copy
            //Person Person01 = new Person("Rana", 30, new Address("Cairo", "Egypt"));
            //Person shallowcopy = Person01.SahllowCopy();
            //Console.WriteLine($"Person01:{Person01}");
            //Console.WriteLine($"shallowcopy:{shallowcopy}");
            //Console.WriteLine(ReferenceEquals(Person01,shallowcopy));
            //Console.WriteLine("After Changing");
            //shallowcopy.Name = "Sara";
            //Console.WriteLine($"Person01:{Person01}");
            //Console.WriteLine($"shallowcopy:{shallowcopy}");
            //shallowcopy.Address.City = "London";
            //Console.WriteLine("After Changing Address");
            //Console.WriteLine($"Person01:{Person01}");
            //Console.WriteLine($"shallowcopy:{shallowcopy}");
            #endregion
            #region DeepCopy
            //Person Person01 = new Person("Rana", 30, new Address("Cairo", "Egypt"));
            //Person deepcopy = Person01.DeepCopy();
            //Console.WriteLine($"Person01:{Person01}");
            //Console.WriteLine($"deepcopy:{deepcopy}");
            //Console.WriteLine(ReferenceEquals(Person01, deepcopy));
            //Console.WriteLine("After Changing");
            //deepcopy.Name = "Sara";
            //Console.WriteLine($"Person01:{Person01}");
            //Console.WriteLine($"deepcopy:{deepcopy}");
            //deepcopy.Address.City = "London";
            //Console.WriteLine("After Changing Address");
            //Console.WriteLine($"Person01:{Person01}");
            //Console.WriteLine($"deepcopy:{deepcopy}");
            #endregion
            #region Array.Clone()
            //int[] Numbers01 = { 1, 2, 3, 4, 5 };
            //int[] Numbers02 = (int[])Numbers01.Clone();
            //Console.WriteLine(Numbers01[0]);//1
            //Console.WriteLine(Numbers02[0]);//1
            //Numbers02[0] = 100;
            //Console.WriteLine("After Change");
            //Console.WriteLine(Numbers01[0]);
            //Console.WriteLine(Numbers02[0]);
            //-----------------------------
            //string[] Names01 = { "Rana", "Sara" };
            //string[] Names02 = (string[])Names01.Clone();
            //Console.WriteLine(Names01[0]);
            //Console.WriteLine(Names02[0]);
            //Names02[0] = "Amr";
            //Console.WriteLine(Names01[0]);
            //Console.WriteLine(Names02[0]);
            //----------------------






            //StringBuilder[] Names01 = { new StringBuilder("Ahmed"), new StringBuilder("Omar") };
            //StringBuilder[] Names02 = (StringBuilder[])Names01.Clone();
            //Console.WriteLine(Names01[0]);
            //Console.WriteLine(Names02[0]);
            //Names02[0].Append("Amr");
            //Console.WriteLine("After Change");
            //Console.WriteLine(Names01[0]);
            //Console.WriteLine(Names02[0]); 
            #endregion
            #region IClonable
            //Employee employee01 = new Employee(10, "Rana", new Department(2, "CS"));
            //Employee employee02 = (Employee)employee01.Clone();
            //Console.WriteLine(employee01);
            //Console.WriteLine(employee02);
            //employee02.Id = 15;
            //employee02.Name = "Ahmed";
            //employee02.Dept.Name = "IT";
            //Console.WriteLine("After Change");
            //Console.WriteLine(employee01);
            //Console.WriteLine(employee02);

            #endregion
            #endregion

        }
        public static void PrintShapeInfo(IShape shape)
        {
            if (shape == null) return;
            
                Console.WriteLine($"{shape.GetType().Name}--{shape.Area()}--{shape.Perimeter()}");
            
        }
    }
}
