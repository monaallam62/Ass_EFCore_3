using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_3.Models
{
    public class Profile
    {
        public int ProfileId { get; set; }
        public string Bio { get; set; }
        public string Website { get; set; }
        public string Logo { get; set; }

        public Organizer Organizers { get; set; }

    }
}
