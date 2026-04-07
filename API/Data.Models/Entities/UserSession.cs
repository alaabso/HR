using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Entities
{
    public class UserSession
    {
        public int Id { get; set; } 
        public string UserName { get; set; }

        public string Token { get; set; }

        public string Role { get; set; }

        public int ExpireIn { get; set; }

        public DateTime ExpireTimeStamp { get; set; }
        public int EmployeeId { get; set; }

        public string CellPhone { get; set; }
        public string FullName { get; set; }
        public bool otpPassed { get; set; } = false;
    }
}
