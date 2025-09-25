using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_3CSharp
{
    internal class JoinLinqClass
    {
    }
    public class Customer
    { 
        public int Id { get; set; } 
        public string Name { get; set; }
    }
    public class Order
    { 
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public string ProductName { get; set; }
    }


}
