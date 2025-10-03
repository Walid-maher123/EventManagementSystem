using AutoMapper;
using DomainLayer.Models;
using DTOs.RegistrationDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementationLayer.Mappers
{
    public class RegisterMapper :Profile
    {
        public RegisterMapper()
        {
            CreateMap<CreateRegisterDTO, Registration>();
            CreateMap<Registration, DetailsOfRegisterDTO>()
                .ForMember(dest=>dest.EventName,src=>src.MapFrom(src=>src.Event.Title))
                .ForMember(dest => dest.Name, src => src.MapFrom(src => src.User.DisplayName));
        }
    }
}
