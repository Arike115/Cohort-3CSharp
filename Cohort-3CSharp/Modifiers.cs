using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_3CSharp
{
    //access modifiers
     class Modifiers
    {
        //constructor
        public Modifiers() 
        {
        }  
        //field
        public static int v = 56; //field
        public string Name { get; set; } //property

        //----Members of a class
        //fields
        //methods
        //properties
        //constructors
        //destructors
        //indexers

        //types of access modifiers
        //public
        //private
        //protected
        //internal

        //method
        public static void Class1(int i, string y, double x)
        {

            if (i == 102 && y == "hello" && x == 67.9)
            {
                Console.WriteLine("your pin digit is correct");

            }
            else
            {
                Console.WriteLine("invlaid input");
            }

        }
        private static int Class2()
        {
            return 34;
        }
        public static int Class4(int x,int w)
        {
            return x + w;   
        }
        public static void Class3(int x)
        {
            Console.WriteLine(x);
        }
    }
}
