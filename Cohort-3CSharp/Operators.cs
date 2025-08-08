using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_3CSharp
{
    //arithmetic operators +,-,*,/,%,++,__
    //assignment operators =,+=,-=,*=,/=,%=,!=
    //comparison operators ==, !=, >, <,>=, <=
    //logical operators &&,||,!
    public class Operators
    {
        //method
        static int value = 45;
        static int value2 = 50;
        public static void MyMethod1()
        {
            int v = 90;
            int x = 34;
            var data = v - x;
            Console.WriteLine(data);

        }
        
        public static void MyMethod2() 
        
        {
            var result = value + value2;
            Console.WriteLine(result);
        }
        
        public static void MyMethod3()
        {
            var result = value2 * value;
            Console.WriteLine(result);

        }

    }
   
}
