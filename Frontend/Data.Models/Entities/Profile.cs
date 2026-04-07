using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Entities
{
    public class Profile
    {
        public int Id { get; set; }

        public int employeeid { get; set; }

        public string Cellphone { get; set; }

        public string Line { get; set; }

        public string Email { get; set; }

        public string Calendar { get; set; }

        public string Nationality { get; set; }

        public string IspersonwithDisability { get; set; }

        public string MarialStatus { get; set; }

        public string PayrollCurrenty { get; set; }

        public string Overtimeapplicable { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal Salary { get; set; }
    }
}
