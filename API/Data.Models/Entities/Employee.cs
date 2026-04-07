using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Entities
{
    public class Employee
    {

        public int EmployeeId { get; set;}

        public string FullName { get; set;}

        public DateTime HireDate { get; set;}
        public DateTime DOB { get; set; }

        public int PossitionId { get; set;}

        public string IsManager { get; set;}

        public int officelocation { get; set;}

        public string Company { get; set; } = "NC";

        public int? CompanyId { get; set; }

    }
}
