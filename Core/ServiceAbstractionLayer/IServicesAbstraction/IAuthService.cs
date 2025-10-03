using DTOs.AuthDTOs;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstractionLayer.IServicesAbstraction
{
    public interface IAuthService
    {
        Task<AuthResultDTO> RegisterAsync(RegisterDTO registerDTO);

        Task<AuthResultDTO> LoginAsync(LogintDTO logintDTO);
        
    }
}
