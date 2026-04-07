using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Entities
{
    public class Position
    {
        public int Id { get; set; }

        public int jobid { get; set; }

        public string Description { get; set; }

        public int DepartmentId { get; set; }

        public DateTime ActivationDate { get; set; }

        public string Retirement { get; set; } 

        public Boolean IsInternship { get; set; }

        public string ReportsToPossion { get; set; }

        public Boolean isFilled { get; set; } = false;

        public DateTime CreationDate { get; set; } = System.DateTime.Now;
        public int? Company { get; set; }
    }
}
