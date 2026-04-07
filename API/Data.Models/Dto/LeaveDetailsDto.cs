using Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Dto
{
    public class LeaveDetailsDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public decimal Days { get; set; }
        public LeaveTypeClass LeaveType { get; set; } = LeaveTypeClass.Annual;
        public string Comment { get; set; }

        public DateTime CreatedDate { get; set; } = System.DateTime.Now;

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string Status { get; set; }

        public int CreatedBy { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

    }
}
