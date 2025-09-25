using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_3CSharp
{
    public class ElementOperatorsClass
    {
        public static void ElementMethod()
        {
            int[] Element1 = { 3, 4, 2, 2, 6, 6, 5, 7, 8, 1, 1, 20 };
            int[] Element2 = {};

            var first = Element1.FirstOrDefault();
            Console.WriteLine(first);
            var last = Element1.LastOrDefault();
            Console.WriteLine(last);
            var element = Element1.ElementAtOrDefault(3);
            Console.WriteLine(element);

        }
    }

    public class QuantifierOperatorsClass
    {
        //any
        //all
        //contain
        public static void AnyMethod()
        {
            int[] Element1 = { 3, 4, 2, 2, 6, 6, 5, 7, 8, 1, 1, 20 };

            var anygreatervalue = Element1.Any(x => x > 3);
            Console.WriteLine(anygreatervalue);

            var allgreatervalue = Element1.All(p => p > 3);
            Console.WriteLine(allgreatervalue);

            var cont = Element1.Contains(5);
            Console.WriteLine(cont);
        }
    }

    public class AggregateOperatorsClass
    {
        //sum
        //max
        //min
        //count
        //aggregate
        //average
        public static void AggMethod()
        {
            int[] Element1 = { 3, 4, 2, 2, 6, 6, 5, 7, 8, 1, 1, 20 };

            var count = Element1.Count(x => x % 2 ==0);
            Console.WriteLine(count);
            var sum = Element1.Sum();
            Console.WriteLine(sum);
            var max = Element1.Max();
            Console.WriteLine(max);
            var min = Element1.Min();
            Console.WriteLine(min);
            var ave = Element1.Average();
            Console.WriteLine(ave);
        }
    }
}
