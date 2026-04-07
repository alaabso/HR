using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models.Entities
{
    public class Calendars
    {
        public int Id { get; set; }
        public string CalendarName { get; set; }
        public string Description { get; set; }
        public string BackgroundColor { get; set; }
    }
}
