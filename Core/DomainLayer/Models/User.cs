using Microsoft.AspNetCore.Identity;
namespace DomainLayer.Models
{
    public class User :IdentityUser<int>
    {
        public string DisplayName { get; set; } = null!;
    }
}
