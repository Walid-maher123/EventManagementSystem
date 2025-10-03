namespace DomainLayer.Models
{
    public class Category : BaseEntity<int>
    {
        public string Name { get; set; } = null!;
    }
}
