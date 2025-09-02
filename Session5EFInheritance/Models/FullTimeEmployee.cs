using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session5EFInheritance.Models
{
    public class FullTimeEmployee:Employee
    {
        public decimal Salary { get; set; }
        public DateTime StartDate { get; set; }
    }
}
