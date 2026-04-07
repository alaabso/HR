using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Entities
{
    public class Documents
    {
        public int id { get; set; }

        [NotMapped]
        public IFormFile files { get; set; }

        public string? filepath { get; set; }
        public string? FileName { get; set; }
        public DateTime? datecreated { get; set; }
        public DateTime? Datemodified { get; set; }
        public int EmployeeId { get; set; }

        public int fileType { get; set; }
    }
}
