using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Entities
{
    public class Profile
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public string Cellphone { get; set; }

        public string Line { get; set; }

        public string Email { get; set; }

        public string Calendar { get; set; }

        public string Nationality { get; set; }

        public Boolean IspersonwithDisability { get; set; }

        public string MarialStatus { get; set; }

        public string PayrollCurrenty { get; set; }

        public Boolean Overtimeapplicable { get; set; }

        public string Gender { get; set; }

        public decimal Salary { get; set; }

        public string? IdCardNumber { get; set; }
        public string? PassportNumber { get; set; }

    }
}
