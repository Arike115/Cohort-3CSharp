using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_3CSharp
{
    public class projection
    {
       public static void SelectValue()
        {
            //query syntax 
            var data = (from emp in Users.GetUser()
                        select emp.FirstName).ToList();
            
            //method syntax
            var data2 = Users.GetUser().ToList();
            var values = data2.OrderBy(x => x.Salary).ThenBy(x => x.FirstName);
            foreach (var value in values)
            {
                Console.WriteLine(value.FirstName +"    " + value.LastNamne + "   " +value.Salary);
            }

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
