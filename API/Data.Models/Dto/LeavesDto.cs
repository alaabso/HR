using Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Dto
{
    public class LeavesDto
    {
        public int Id { get; set; }
        public long EmployeeId { get; set; }
                                                                  //Reference
        public string FullName { get; set; }
        public LeaveTypeClass LeaveType { get; set; } = LeaveTypeClass.Annual;
        public decimal Days { get; set; }
        public string Comment { get; set; }
        public DateTime RequestDate { get; set; } = new DateTime();
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? ApprovedStartDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public long CreatedBy { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
