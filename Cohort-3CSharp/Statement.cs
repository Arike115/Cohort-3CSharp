using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_3CSharp
{
    //access modifiers
    //private
    //public
    //internal
    //protected
     class Statement
    {
        //field
        //method
        //constructor
        //destructor
        //properties
        //indexers
        public static int v = 90; //field
        private static string x = "hello";
        public static int MyProperty { get; set; } //property
        public static void MyMethod(int v,string x, double b) //method
        {
            int y = 78;
            v = 2;
            Console.WriteLine(v);
        }

        public static void MyMethod2() //method
        {
            v = 56;
            Console.WriteLine(v);
        }
    }


}
