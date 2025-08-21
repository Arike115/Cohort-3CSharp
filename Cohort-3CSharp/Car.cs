using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_3CSharp
{
    //derived class
    public class Car : Bus,IAutomobile
    {
        public string Name { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public static void Booth()
        {
            Console.WriteLine();
        }

        public  void MyMethod1()
        {
            Console.WriteLine("hello world");
        }

      
    }

    public class Bus : Truck
    {
        public static void Chair()
        {

        }
    }

    public class Truck
    {
        public static void Wheel()
        {

        }
    }
}
