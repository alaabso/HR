using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Entities
{
    public class Titles
    {
        public int id { get; set; }

        [StringLength(250)]
        public string title { get; set; }
        public int? Company { get; set; }
    }
}
