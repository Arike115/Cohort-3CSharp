using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_3CSharp
{
    public delegate void HelloFunction(string message);
    //delegate
    //delegate is a function pointer 
    //delegate is a function type pointer
    public class Calculator//class
    {
      public static void Hello (string message)
        {
            Console.WriteLine(message);
        }
    }

  

}
