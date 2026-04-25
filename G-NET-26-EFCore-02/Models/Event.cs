using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_EFCore_02.Models
{
    public class Event
    {
        public int Id { get; set; }

        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public int MaxAttendees { get; set; }

        public int OrganizerId { get; set; }
        public Organizer Organizer { get; set; } = default!;


        public int? ParentEventId { get; set; }
        public Event ParentEvent { get; set; } = default!;   
        public ICollection<Event> Sessions { get; set; } = new  HashSet<Event>();

        public ICollection<Registration> Registrations { get; set; } = new HashSet<Registration>();
    }
}
