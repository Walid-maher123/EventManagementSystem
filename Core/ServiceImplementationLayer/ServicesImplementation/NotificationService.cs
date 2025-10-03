using DomainLayer.Contract;
using DomainLayer.Models;
using DTOs.NotificationDTOs;
using ServiceAbstractionLayer.IServicesAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementationLayer.ServicesImplementation
{
    public class NotificationService : INotificationService
    {
        private readonly IUnitOfWork _uow;

        public NotificationService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task AddNotificationAsync(CreateNotificationDTO dto)
        {
            var notification = new Notification
            {
                UserId = dto.UserId,
                EventId = dto.EventId,
                Message = dto.Message,
                CreatedAt = DateTime.UtcNow
            };

            await _uow.Repository<Notification, int>().AddAsync(notification);
            await _uow.SaveChangesAsync();
        }
    }
}
