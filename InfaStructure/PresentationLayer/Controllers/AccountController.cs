using DTOs.AuthDTOs;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstractionLayer.IServicesAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class AccountController :ControllerBase
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost]
        public async Task<ActionResult> SignUp(RegisterDTO registerDTO)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
           var DateRegisteration= await _authService.RegisterAsync(registerDTO);

            return Created(" ", DateRegisteration);
        }

        [HttpPost("Login")]
        public async Task<ActionResult> SignIn(LogintDTO logintDTO)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            var DataLogin = await _authService.LoginAsync(logintDTO);
            return Created(" ", DataLogin);
        }
    }
}
