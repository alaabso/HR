using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Entities
{
    public class Leave_old
    {
        public int Id { get; set; }

        [ForeignKey("Employee")]
        public int EmployeeID { get; set; }
        public Employee? Employee { get; set; }
        public string LeaveType { get; set; }
        public int Days { get; set; }
        public string Comment { get; set; }
        public DateTime RequestDate { get; set; } = new DateTime();
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime ApprovedStartDate { get; set; }
        public DateTime ApprovedDate { get; set; }
        public int ApprovedLineManagerId { get; set; }
        public int ApprovedHRId { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
}