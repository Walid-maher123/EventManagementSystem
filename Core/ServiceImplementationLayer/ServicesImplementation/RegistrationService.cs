using AutoMapper;
using DomainLayer.Contract;
using DomainLayer.Models;
using DTOs.RegistrationDTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Extensions.Logging;
using ServiceAbstractionLayer.IServicesAbstraction;
using ServiceImplementationLayer.Exceptions;
using ServiceImplementationLayer.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementationLayer.ServicesImplementation
{
    public class RegistrationService : IRegistrationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RegistrationService> _logger;
        private readonly IMapper _mapper;
        private readonly UserManager<User> _userManager;

        public RegistrationService(IUnitOfWork unitOfWork,
            ILogger<RegistrationService> logger,
            IMapper mapper,UserManager<User> userManager)
        {
           _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
            _userManager = userManager;
        }
        public async Task<CreateRegisterDTO> CreateRegisterOfEventAsync(CreateRegisterDTO registerDTO)
        {
            var user = await _userManager.FindByIdAsync(registerDTO.UserId.ToString ());
            if (user == null)
                throw new Exception("User Not Found.");

            var dataOfEvent = await _unitOfWork.Repository<Event, int>().
                GetByIdAsync(new EventSpecification(registerDTO.EventId));

            if (dataOfEvent == null)
                throw new Exception("Event Not Found.");
   

            var dataconverted = _mapper.Map<Registration>(registerDTO);
            await _unitOfWork.Repository<Registration,int>().AddAsync(dataconverted);

            try
            {
                int result = await _unitOfWork.SaveChangesAsync();
                if (result > 0)
                    return registerDTO;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Some Error when process of registration");
                throw;
            }
            throw new DatabaseOperationException("Failed to create process of  Registration. No rows were affected");
        }

        public async Task<DetailsOfRegisterDTO> GetByUserIdAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null) 
                throw new Exception("User Not Found Please Login");

            var DataById= await _unitOfWork.Repository<Registration,int>()
                .GetByIdAsync(new RegistrationSpecification(id));
            if (DataById == null) 
                throw new RegistrationByIdNotFound(id);

            return _mapper.Map<DetailsOfRegisterDTO>(DataById);
        }
    }
}
