using DTOs.CategoryDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstractionLayer.IServicesAbstraction
{
    public interface ICategotyService
    {
        Task<CategoryDTO> AddCategoryAsync(CategoryDTO CategoryNAme);

        Task<string> DeleteCategoryAsync(int id);

    }
}
