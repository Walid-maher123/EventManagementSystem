using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.EventDTOs
{
    public class EventDTO
    {
        public string Title { get; set; } = null!;
        public DateTime DateTime { get; set; }
        public string Location { get; set; } = null!;
        public int MaxAttendees { get; set; }
        public string OrganizerName { get; set; } = null!;
        public string CategoryName { get; set; } = null!;
        public string Status { get; set; } = null!;
        public bool PaymentRequired { get; set; }
    }
}
