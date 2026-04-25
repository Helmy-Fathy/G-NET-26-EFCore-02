using G_NET_26_EFCore_02.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_EFCore_02.Models
{
    public class Badge
    {
        public int Id { get; set; }

        public string BadgeNumber { get; set; } = default!;
        public DateTime IssuedDate { get; set; }

        public Tier Tier { get; set; } = Tier.Standard;

        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; } = default!;
    }
}
