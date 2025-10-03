using DomainLayer.Contract;
using DomainLayer.Models;
using DTOs.CategoryDTOs;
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
    public class CategoryService : ICategotyService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<CategoryDTO> AddCategoryAsync(CategoryDTO CategoryName)
        {
            if (CategoryName == null)
                throw new ArgumentNullException("The Category is null please Enter CategoryName");
            var CategoryData = new Category()
            {
                Name = CategoryName.Name
            };
            await _unitOfWork.Repository<Category,int>().AddAsync(CategoryData);
            int result=await _unitOfWork.SaveChangesAsync();
            if (result > 0)
                return CategoryName;
            throw new DatabaseOperationException("Failed to create the Category. No rows were affected");
        }

        public async Task<string> DeleteCategoryAsync(int id)
        {
            var DataById =  await _unitOfWork.Repository<Category, int>().GetByIdAsync(new CategorySpecification(id));
            if (DataById == null)
                throw new CategoryByIdNotFoundException(id);
            await _unitOfWork.Repository<Category, int>().DeleteAsync(DataById);
            int result = await _unitOfWork.SaveChangesAsync();
            if (result > 0) return $"The Category {DataById.Name}is deleted";
            throw new DatabaseOperationException("Failed to Delete the Category. No rows were affected");

        }
    }
}
