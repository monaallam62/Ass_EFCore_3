using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_3.Models
{
    public class Organizer
    {
        public int OrganizerId { get; set; }
        public string Name { get; set; }
        public string? CompanyName { get; set; }

        public Profile Profiles { get; set; }

        public ICollection<OrganizerEvent>? Events { get; set; }
    }
}
