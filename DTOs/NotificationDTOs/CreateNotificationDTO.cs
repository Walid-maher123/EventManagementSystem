using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.NotificationDTOs
{
    public class CreateNotificationDTO
    {
        public int UserId { get; set; }
        public int? EventId { get; set; }
        public string Message { get; set; } = null!;
    }
}
