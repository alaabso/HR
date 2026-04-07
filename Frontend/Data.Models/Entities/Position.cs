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

      

        public int DepartmentId { get; set; }

        public DateTime ActivationDate { get; set; }

        public string Retirement { get; set; } 

        public string IsInternship { get; set; }

        public int ReportsToPossion { get; set; }




    }
}
