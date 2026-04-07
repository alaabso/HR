using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Dto
{
    public class PositionsDto
    {
        public int Id { get; set; }

        public int jobid { get; set; }

        public string job { get; set; }
        public int DepartmentId { get; set; }

        public string Department { get; set; }

        public DateTime ActivationDate { get; set; }

        public string Retirement { get; set; }

        public Boolean IsInternship { get; set; }

        public string ReportsToPossion { get; set; }
        public string Description { get; set; }

    }
}
