namespace DomainLayer.Models
{
    public class Event:BaseEntity<int>
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime DateTime { get; set; }
        public string Location { get; set; } =null!;
        public int MaxAttendees { get; set; }
        public int OrganizerId { get; set; }
        public User Organizer { get; set; } = null!;
        public Status Status { get; set; } 
        public bool PaymentRequired { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

    }
}
