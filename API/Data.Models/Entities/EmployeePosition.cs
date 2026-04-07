using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Entities
{
    public class EmployeePosition
    {

        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public int Positionid { get; set; }

        public string StartDate { get; set; }

        public String EndDate { get; set; }

    }
}
