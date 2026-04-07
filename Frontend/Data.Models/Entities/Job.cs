using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Entities
{
    public class Job
    {
        public int Id { get; set; }

        public string job { get; set; }

        public string Description { get; set; }

        public int titleid { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal FTE { get; set; }

        public string Maximumposition { get; set; }


    }
}
