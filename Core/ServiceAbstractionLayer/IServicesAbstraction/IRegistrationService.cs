using DTOs.RegistrationDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstractionLayer.IServicesAbstraction
{
    public interface IRegistrationService
    {
        Task<CreateRegisterDTO> CreateRegisterOfEventAsync(CreateRegisterDTO registerDTO);
        Task<DetailsOfRegisterDTO> GetByUserIdAsync(int id);
    }
}
