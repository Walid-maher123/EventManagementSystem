using AutoMapper;
using DomainLayer.Models;
using DomainLayer.Models.Enums;
using DTOs.EventDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementationLayer.Mappers
{
    public class EventMapper :Profile
    {
        public EventMapper()
        {
            CreateMap<Event, EventDTO>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.OrganizerName, opt => opt.MapFrom(src => src.Organizer.DisplayName))
                .ForMember(dest=>dest.Status,opt=>opt.MapFrom(src=>src.Status.ToString()));
            CreateMap<Event, EventDetailsDTO>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.OrganizerName, opt => opt.MapFrom(src => src.Organizer.DisplayName))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
          
            CreateMap<CreateEventDTO,Event >();
            CreateMap<UpdateEventDTO, Event>()
                .ForMember(dest => dest.Status,
                opt => opt.MapFrom(src => Enum.Parse<Status>(src.Status, true)));

        }
    }
}
