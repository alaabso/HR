using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Dto
{
    public class ProfileDto
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public string fullname { get; set; }

        public DateTime HireDate { get; set; }

        public DateTime DOB { get; set; }

        public string IsManager { get; set; }

        public int possitionID { get; set; }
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
