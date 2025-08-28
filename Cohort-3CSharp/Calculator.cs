using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_3CSharp
{
    //Generics
    public class Calculator<T> //class
    {
        public T Name { get; set; }

        public static bool AreEqual(T value1, T value2) //method
        {
            return value1.Equals(value2);
        }

        public static void Addition(int value1, string value2) //method
        {
        }
        public static bool Subtraction(string value1, T value2, int value3) //method
        {
            return value1.Equals(value2);
        }

        public void MyMethod()
        {

        }
    }

  

}
