using AutoMapper;
using DomainLayer.Contract;
using DomainLayer.Models;
using DTOs.EventDTOs;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using ServiceAbstractionLayer.IServicesAbstraction;
using ServiceImplementationLayer.Exceptions;
using ServiceImplementationLayer.Specifications;
using System.Buffers;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace ServiceImplementationLayer.ServicesImplementation
{
    public class EventService : IEventServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<EventService> _logger;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;

        public EventService(IUnitOfWork unitOfWork,
            ILogger<EventService> logger,IMapper mapper,
            IMemoryCache cache)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
            _cache = cache;
        }

        public async Task<PagenationOfEventDTO> GetAllEventAsync
            (QueryParamEvent? queryParam)
        {

            var CacheKey= "Events";
            if (_cache.TryGetValue(CacheKey, out PagenationOfEventDTO? cachedData))
            {
                _logger.LogInformation("✅ Data fetched from MEMORY cache");
                return cachedData!;
            }
            var CacheResult= _cache.GetOrCreateAsync(CacheKey, async entry =>
            {
                entry.Size = 1;
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
                var spec = new Specifications.EventSpecification(queryParam);
                var dataOfEvents = await _unitOfWork.Repository<Event, int>().GetAllAsync(spec);

                if (!dataOfEvents.Any())
                {
                    _logger.LogWarning("No events found matching the specified criteria.");
                    return new PagenationOfEventDTO
                    {
                        TotalCount = 0,
                        PageSize = queryParam!.PageSize,
                        CurrentPage = queryParam.PageNumber,
                        Events = Enumerable.Empty<EventDTO>()
                    };
                }

                var eventDTO = _mapper.Map<IEnumerable<Event>, IEnumerable<EventDTO>>(dataOfEvents);

                return new PagenationOfEventDTO
                {
                    TotalCount = await _unitOfWork.Repository<Event, int>().CountAsync(spec),
                    PageSize = queryParam!.PageSize,
                    CurrentPage = queryParam.PageNumber,
                    Events = eventDTO
                };
            });
            return await CacheResult; 

        }

        public async Task<EventDetailsDTO> GetEventByIdAsync(int id)
        {
            var spec = new Specifications.EventSpecification(id);
            var EventData = await _unitOfWork.Repository<Event, int>().GetByIdAsync(spec);
            if(EventData==null)
            {
                _logger.LogWarning("Event with ID {EventId} not found.", id);
              throw new EventByIdNotFoundException(id);
            }
            return _mapper.Map<Event, EventDetailsDTO>(EventData);
        }


        public async Task<CreateEventDTO> CreateEventAsync(CreateEventDTO eventDTO)
        {
            if (eventDTO == null)
                throw new ArgumentNullException(nameof(eventDTO));

            var DateOfEvent = _mapper.Map<Event>(eventDTO);
            await _unitOfWork.Repository<Event, int>().AddAsync(DateOfEvent);
           try
            {
                var result = await _unitOfWork.SaveChangesAsync();
                if (result > 0)
                {  
                    _cache.Remove("Events");
                    return eventDTO;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating a new event.");
                throw;
            }

            throw new DatabaseOperationException("Failed to create the Event. No rows were affected");

        }


        public async Task<UpdateEventDTO> UpdateEventAsync(int id, UpdateEventDTO eventDTO)
        {
            var DataById= await _unitOfWork.Repository<Event,int>()
                .GetByIdAsync(new EventSpecification(id));
            if(DataById==null)
                throw new EventByIdNotFoundException(id);
            _mapper.Map(eventDTO, DataById);
            await _unitOfWork.Repository<Event,int>().UpdateAsync(DataById);
            try
            {
                int Result = await _unitOfWork.SaveChangesAsync();
                if (Result > 0)
                {
                    _cache.Remove("Events");
                    return eventDTO;
                }
            }
            catch(Exception ex) 
            {
                _logger.LogError(ex, " error occurred while Update a new event.");
                throw;
            }

            throw new DatabaseOperationException("Falid to Update the event . No rows were affected ");
         }


        public async Task<DeleteEventDTO> DeleteEventAsync(int id)
        {
            var DataById= await _unitOfWork.Repository<Event,int>().GetByIdAsync(new EventSpecification(id));
            if (DataById==null)
                throw new EventByIdNotFoundException(id);
            
           await  _unitOfWork.Repository<Event,int>().DeleteAsync(DataById);
            try
            {
                int Result = await _unitOfWork.SaveChangesAsync();
                if (Result > 0)
                {
                    _cache.Remove("Events");
                    return new DeleteEventDTO
                    {
                        Title = DataById.Title,
                        Description = DataById.Description,
                    };
                }
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Some When Delete Event");
                throw;
            }
            throw new DatabaseOperationException
                ("Falid to Delete the event . No rows were affected ");


        }

    }
}
