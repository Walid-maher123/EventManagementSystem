using DTOs.CategoryDTOs;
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
    public class CategoryController :ControllerBase
    {
        private readonly ICategotyService _categotyService;

        public CategoryController(ICategotyService categotyService)
        {
            _categotyService = categotyService;
        }

        [HttpPost]
        public async Task<ActionResult> AddCategory(CategoryDTO categoryName)
        {
            if(!ModelState.IsValid) 
                return BadRequest(ModelState);
           var DataofCategory=await _categotyService.AddCategoryAsync(categoryName);
            return Created(" ", DataofCategory);
        }
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteCategory(int id)
        {
          var data= await _categotyService.DeleteCategoryAsync(id);
            return Ok( data);
        }
    }
}
