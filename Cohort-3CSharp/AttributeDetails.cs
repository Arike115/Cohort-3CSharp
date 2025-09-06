using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cohort_3CSharp
{
    public class AttributeDetails
    {
        [Required]
        public string Name { get; set; }
        public string Description { get; set; }
        public  int  Id { get; set; }
        [(decimal 2)]
        public decimal Amount {  get; set; }
        
    }
}
