using DTOs.RegistrationDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Internal;
using ServiceAbstractionLayer.IServicesAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PresentationLayer.Controllers
{
    [ApiController]
    [Route("api[Controller]")]
    public class RegistrationController :ControllerBase
    {
        private readonly IRegistrationService _registeredServices;

        public RegistrationController(IRegistrationService registeredServices)
        {
           _registeredServices = registeredServices;
        }

        [HttpPost]
        public async Task<ActionResult> RegisterOfEvent (CreateRegisterDTO createRegister)
        {
            if(!ModelState.IsValid) 
                return BadRequest(ModelState);
            var Data= await _registeredServices.CreateRegisterOfEventAsync(createRegister);
            return Created("",Data);
         }

        [HttpGet("{id:int}")]
        public async Task<ActionResult> GetByIdUser(int id)
        {
            var DataByIdUser = await _registeredServices.GetByUserIdAsync(id);

            return Ok(DataByIdUser);
        }
    }
}
