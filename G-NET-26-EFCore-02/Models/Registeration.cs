using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_EFCore_02.Models
{
    public class Registration
    {
        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; } = default!;

        public int EventId { get; set; }
        public Event Event { get; set; } = default!;

        public string? Note { get; set; }
        public DateTime RegisteredAt { get; set; }
    }
}
