using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.PayPalDTOs
{
    public class PayPalOptionsDTO
    {
        public string ClientId { get; set; } = null!;
        public string ClientSecret { get; set; } = null!;
        public string Environment { get; set; } = "Sandbox";
        public string Currency { get; set; } = "USD";
        public string ReturnUrl { get; set; } = null!;
        public string CancelUrl { get; set; } = null!;
        public string? WebhookId { get; set; }
    }
}
