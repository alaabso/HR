using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Data.Models.Entities
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum LeaveTypeClass
    {
        Annual = 1, 
        Medical = 2,
        Maternity = 3, 
        Paternity = 4, 
        Unpaid = 5,
        Overtime = 6,
    }
}
