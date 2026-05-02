using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_3.Models
{
    public class OrganizerEvent
    {
        public int OrganizerId { get; set; }
        public Organizer Organizer { get; set; }
        [Key]
        public int EventId { get; set; }
        public Event Event { get; set; }


    }
}
