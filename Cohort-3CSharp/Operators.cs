using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_3CSharp //project name
{
    public class Operators //class name
    {
        static int x = 34; //single variable 
        static int[] values = { 2, 3, 4, 5, 6, 7, 8, 9, 0, 1, 9, }; //array
        public static void MyMethod() //method
        {
           // Console.WriteLine(x);
            foreach(var value in values)
            {
                Console.WriteLine(value);

            }
        }

        public static double VatCalculator(double amount)
        {
            var result = 7.5 / 100 * amount;
            return result;
        }
    }
   
}
