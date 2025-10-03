namespace DomainLayer.Models
{
    public class Notification : BaseEntity<int>
    {
        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public int? EventId { get; set; }
        public Event? Event { get; set; } 

        public string Message { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
    }
}
