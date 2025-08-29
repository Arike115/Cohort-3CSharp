using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_3CSharp
{
    //derived class
    public class Employee :Employer
    {
        public override void UserDetails()
        {
            Console.WriteLine("the method get employee details");        
        }
    }
    public class Employer //base class
    {
        public virtual void UserDetails()
        {
            Console.WriteLine("the method get employer details");
        }

        public static void UserList()
        {
            Console.WriteLine("the method get employer List");
        }
    }
}
