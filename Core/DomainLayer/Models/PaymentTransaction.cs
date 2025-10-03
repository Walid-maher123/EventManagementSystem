namespace DomainLayer.Models
{
    public class PaymentTransaction : BaseEntity<int>
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int EventId { get; set; }
        public Event Event { get; set; } = null!;

        public decimal Amount { get; set; }
        
        public PaymentStatus Status { get; set; }
        public DateTime TransactionDate { get; set; }

    }
}
