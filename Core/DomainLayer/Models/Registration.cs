namespace DomainLayer.Models
{
    public class Registration :BaseEntity<int>
    {

       public  int UserId { get; set; }

        public User User { get; set; } = null!;

        public int EventId { get; set; }

        public Event Event { get; set; } = null!;

        public PaymentStatus PaymentStatus { get; set; } 
    }
}
