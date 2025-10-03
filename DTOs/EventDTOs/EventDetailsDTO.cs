using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.EventDTOs
{
    public class EventDetailsDTO
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime DateTime { get; set; }
        public string Location { get; set; } = null!;
        public int MaxAttendees { get; set; }
        public int OrganizerId { get; set; }
        public string OrganizerName { get; set; } = null!;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public string Status { get; set; } =null!;
        public bool PaymentRequired { get; set; }
    }
}
