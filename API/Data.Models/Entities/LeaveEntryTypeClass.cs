using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Data.Models.Entities
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum LeaveEntryTypeClass
    {
        Online = 1,
        Direct = 2,
        Forced = 3,
        Planned = 4,
        Generated = 5,
    }
}
