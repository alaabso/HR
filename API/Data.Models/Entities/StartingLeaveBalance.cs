using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Entities
{
    public class StartingLeaveBalance
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Decimal Balance { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
