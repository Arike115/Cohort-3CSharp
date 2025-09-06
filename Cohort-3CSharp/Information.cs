using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_3CSharp
{
    /// <summary>
    /// this class is for getting information about users 
    /// </summary>
    public  class Information
    {
        /// <summary>
        /// this property is for naming the users
        /// </summary>
        public string Name {  get; set; }

        /// <summary>
        /// this method is for confirming age 
        /// </summary>
        /// <param name="Age"></param>
        /// <exception cref="ArithmeticException"></exception>
        public static void ConfirmAge(int Age)
        {
            if(Age < 18)
            {
               throw new ArithmeticException("Access denied - you must be at least 18 years old");
            }
            else
            {
                Console.WriteLine("Access Granted - you are welcome to the fun party");
            }
        }

        [Obsolete("this method is deprecated. use new one instead.")]
        public static void OldMethod()
        {
            Console.WriteLine("this is an old method");
        }
    }
}
