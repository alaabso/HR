using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Dto
{
    public class JobDto
    {
        public int Id { get; set; }

        public string job { get; set; }

        public string Description { get; set; }

        public int titleid { get; set; }

        public string title { get; set; }

        public decimal FTE { get; set; }

        public string Maximumposition { get; set; }
    }
}
