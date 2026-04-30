using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_3.Models
{
    public class Event
    {
        public int EventId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int MaxAttendees { get; set; }

        public Event? Sessions { get; set; }
        public int? SessionId { get; set; }

        public OrganizerEvent? Organizerss { get; set; } 

        public ICollection<EventAttendee>? EventAttendees { get; set; }
    }
}
