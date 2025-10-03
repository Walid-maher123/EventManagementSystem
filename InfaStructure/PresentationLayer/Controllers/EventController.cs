using DTOs.EventDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstractionLayer.IServicesAbstraction;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class EventController:ControllerBase
    {
        private readonly IEventServices _eventServices;

        public EventController(IEventServices eventServices)
        {
           _eventServices = eventServices;
        }
        [HttpGet]
        public async Task<ActionResult> GetAllEvent([FromQuery] QueryParamEvent? queryParam)
        {
            queryParam ??= new QueryParamEvent(); 

            var DataOfEvent = await _eventServices.GetAllEventAsync(queryParam);

            return Ok(DataOfEvent);

        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult> Details(int id)
        {
            var Data= await _eventServices.GetEventByIdAsync(id);
            return Ok(Data);
        }

        [HttpPost]
        [Authorize(Roles = "Organizer")]
        public async Task<ActionResult> CreateEvent(CreateEventDTO eventDTO)
        {
            if(!ModelState.IsValid)
               return BadRequest(ModelState);

            var Data =await  _eventServices.CreateEventAsync(eventDTO);
            return Created("", Data);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Organizer")]
        public async Task<ActionResult> UpdateEvent(int id,[FromBody]UpdateEventDTO eventDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var date = await _eventServices.UpdateEventAsync(id, eventDTO);
            return Ok(date);

        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteEvent(int id)
        {
            var data =await _eventServices.DeleteEventAsync(id);
            return Ok(data);
        }
        
    }
}
