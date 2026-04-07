using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Dto
{
    public class Email
    {
        public int id { get; set; }
        public string from { get; set; }
        public string to { get; set; }
        public string subject { get; set; }
        public string body { get; set; }
        public string comment { get; set; } = "No comment";
        public string? extraInfo { get; set; }
        public DateTime sentDate { get; set; } = DateTime.Now;
        public string deliveryStatus { get; set; } = "Delivered";
    }
}
