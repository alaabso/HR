using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Entities
{
    public class OTPInfo
    {
        public int Id { get; set; }
        public string OTP { get; set; }
        public string MobileNumber { get; set; }
        public string Email { get; set; }
        public int employeeId { get; set; }
        public DateTime ExpirationTime { get; set; }
    }
}
