using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_3CSharp
{
    public abstract class Store 
    {
       
        int v = 90;
        public int MyProperty { get; set; }
        //abstract method
        public abstract void Alldata();
       
        public void Data()
        {
            Console.WriteLine("data");
        }
    }

    public interface Istore
    {
        void Result();
        void Chalk();

    }

    public class MyClass : Store
    {
        public override void Alldata()
        {
            throw new NotImplementedException();
        }
    }


}
