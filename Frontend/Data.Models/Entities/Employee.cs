using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Entities
{
    public class Employee
    {

        public int EmployeeID { get; set;}

        public string FullName { get; set;}

        public DateTime HireDate { get; set;}

        public int PossitionId { get; set;}

        public string IsManager { get; set;}

        public string officelocation { get; set;}

      

    }
}
