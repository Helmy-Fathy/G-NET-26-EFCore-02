using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_EFCore_02.Models
{
    public class OrganizerProfile
    {
        public int Id { get; set; }

        [Column("Biography",TypeName ="nvarchar(300)")]
        public string Bio { get; set; } = default!;

        [MaxLength(300)]
        public string WebsiteUrl { get; set; } = default!;

        [MaxLength(200)]
        public string LogoUrl { get; set; } = default!;

        public int OrganizerId { get; set; }
        public Organizer Organizer { get; set; } = default!;
    }
}
