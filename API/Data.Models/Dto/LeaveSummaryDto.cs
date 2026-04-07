using Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Dto
{
    public class LeaveSummaryDto
    {
        public long EmployeeId { get; set; }
        public string FullName { get; set; }
        //public LeaveTypeClass LeaveType { get; set; } = LeaveTypeClass.Annual;
        public decimal Days { get; set; }

        public int Supervisor { get; set; }

        public string? Company { get; set; }
    }
}
