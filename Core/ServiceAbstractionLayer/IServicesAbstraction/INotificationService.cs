using DTOs.NotificationDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstractionLayer.IServicesAbstraction
{
    public interface INotificationService
    {
        Task AddNotificationAsync(CreateNotificationDTO dto);

    }
}
