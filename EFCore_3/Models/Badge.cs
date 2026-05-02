using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_3.Models
{
    public class Badge
    {
        public int BadgeId { get; set; }
        public string Number { get; set; }
        public DateTime IssueDate { get; set; }
        public string Tier { get; set; }

        public Attendee Attendees { get; set; }
        [ForeignKey(nameof(Attendees))]
        public int AttendeeBadge { get; set; }


    }
}
