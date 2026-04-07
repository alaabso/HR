using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Entities
{
    public class Leave
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public LeaveTypeClass LeaveType { get; set; } = LeaveTypeClass.Annual;
        public decimal Days { get; set; }
        [StringLength(250)]
        public string Comment { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        [StringLength(100)]
        public string Status { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int SupervisorId { get; set; }
        public LeaveEntryTypeClass LeaveEntryType { get; set; } = LeaveEntryTypeClass.Online;
    }
}
