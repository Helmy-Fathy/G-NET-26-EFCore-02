using Azure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_EFCore_02.Models
{
    public class Attendee
    {
        public int Id { get; set; }

        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;

        public Address Address { get; set; } = default!;

        public Badge Badge { get; set; } = default!;

        public ICollection<Registration> Registrations { get; set; } = new HashSet<Registration>();
    }

    public class Address
    {
        public string Street { get; set; } = default!;
        public string City { get; set; } = default!;
        public string Country { get; set; } = default!;
        public string PostalCode { get; set; } = default!;
    }
}
