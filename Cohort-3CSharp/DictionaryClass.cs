using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_3CSharp
{
    public class DictionaryClass
    {
        public static void MyMethod()
        {
            Dictionary<int, string> kitchenware = new Dictionary<int, string>();
            kitchenware.Add(1, "Cup");
            kitchenware.Add(2, "jug");
            kitchenware.Add(3, "Knife");
            kitchenware.Add(4, "Kettle");
            kitchenware.Add(5, "Pot");
            kitchenware.Add(6, "Cooker");

            foreach(var item in kitchenware)
                Console.WriteLine("Key:{0}  Value : {1}",item.Key, item.Value);
        }
    }
}
