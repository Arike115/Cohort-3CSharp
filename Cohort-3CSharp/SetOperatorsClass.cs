using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_3CSharp
{
    public class SetOperatorClass
    {
       public static void SelectSetOperators()
        {
            int[] Element1 = { 1, 3, 4, 2, 2, 6, 6, 5, 7, 8, 1, 1 ,20};
            int[] Elemenet2 = { 0, 0, 10, 11, 12, 6, 5, 15, 20, 20 };

            var distinct = Element1.Distinct();
            Console.WriteLine("Distinct " + string.Join(",",distinct));

            var union = Element1.Union(Elemenet2);
            Console.WriteLine("Union " + string.Join(",", union));

            var intersect = Element1.Intersect(Elemenet2);
            Console.WriteLine("intersect " + string.Join(",", intersect));

            var except = Element1.Except(Elemenet2);
            Console.WriteLine("except " + string.Join(",", except));

            var concat = Element1.Concat(Elemenet2);
            Console.WriteLine("concat " + string.Join(",", concat));

            var sequence = Element1.SequenceEqual(Elemenet2);
            Console.WriteLine("sequence " + string.Join(",", sequence));

        }
    }





    public class Users
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastNamne { get; set; }
        public int Salary { get; set; }

        public static List<Users> GetUser()
        {
            List<Users> user = new List<Users>
            {
                new Users{Id = 101, FirstName="Gbenga", LastNamne="Dele", Salary = 200000},
                new Users{Id = 102, FirstName="Tom", LastNamne="Deji", Salary = 450000},
                new Users{Id = 103, FirstName="Ben", LastNamne="Micheal", Salary = 450000},
                new Users{Id = 104, FirstName="Shogo", LastNamne="John", Salary = 300000},
                new Users{Id = 105, FirstName="Joy", LastNamne="Precious", Salary = 70000},
                new Users{Id = 106, FirstName="Mary", LastNamne="Grace", Salary = 490000},
                new Users{Id = 107, FirstName="Lory", LastNamne="Moyo", Salary = 80000},
                new Users{Id = 108, FirstName="Happiness", LastNamne="Divine", Salary = 30000},
                new Users{Id = 109, FirstName="Judge", LastNamne="Bisi", Salary = 260000},
                new Users{Id = 110, FirstName="Shola", LastNamne="Chidinma", Salary = 230000},
            };
            return user;
        }

    }
}
