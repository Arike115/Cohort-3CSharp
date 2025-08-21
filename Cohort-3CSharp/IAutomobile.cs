using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_3CSharp
{
      interface IAutomobile 
    {
        string Name { get; set; }
        void MyMethod1();
       

    }

    interface IResult
    {
        void MyMethod2();
        void MyMethod3();
    }

}
