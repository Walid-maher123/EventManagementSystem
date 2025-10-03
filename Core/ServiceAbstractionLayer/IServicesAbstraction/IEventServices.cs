using DomainLayer.Contract;
using DTOs.EventDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstractionLayer.IServicesAbstraction
{
    public interface IEventServices
    {
        Task<PagenationOfEventDTO> GetAllEventAsync(QueryParamEvent? queryParam);

        Task<EventDetailsDTO> GetEventByIdAsync(int id);

        Task<CreateEventDTO> CreateEventAsync(CreateEventDTO eventDTO);

        Task<UpdateEventDTO> UpdateEventAsync(int id, UpdateEventDTO eventDTO);

        Task<DeleteEventDTO> DeleteEventAsync(int id);
    }
}
