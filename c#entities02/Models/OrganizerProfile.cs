using System;
using System.Collections.Generic;
using System.Text;

namespace c_entities02.Models
{
    public class OrganizerProfile
    {
        public int OrganizerProfileId { get; set; }

        public string Biography { get; set; }

        public string Website { get; set; }

        public string Logo { get; set; }

        public int OrganizerId { get; set; }

        public Organizer Organizer { get; set; }
    }
}
