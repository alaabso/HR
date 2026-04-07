using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Entities
{
    public class Blocked
    {
        public int Id { get; set; } 
        public string IpAddress { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}
