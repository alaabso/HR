using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Entities
{
    public class Users
    {
        public int id { get; set; }
        public string email { get; set; }

        public string type { get; set; }

        public string password { get; set; }

        public string phone { get; set; }
        public bool defaultPassword { get; set; } = true;
        public string? oldPassword { get; set; }
    }
}
