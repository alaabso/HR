using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Dto
{
    internal class EmployeeDto
    {
        public int EmployeeId { get; set; }

        public string FullName { get; set; }

        public DateTime HireDate { get; set; }
        public DateTime DOB { get; set; }

        public string Possition { get; set; }  //Positions

        public string Level { get; set; } //From type in Employees

        public int location { get; set; }

        public string Company { get; set; }

        public string Department { get; set; }  //Departments

        public string Manager { get; set; } //From reports to in positions

        public string Type { get; set; } //fro position type

    }
}
