using EventBooking.Application.DTOs.Categories;
using EventBooking.Application.Interfaces;
using EventBooking.Application.Interfaces.Services;
using EventBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventBooking.Infrastructure.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        public CategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<CategoryDto>> GetAll()
        {
            return await _unitOfWork.Repository<Category, int>().Query()
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description
                }).ToListAsync();
        }

        public async Task<CategoryDto> GetById(int categoryId)
        {
            var category = await _unitOfWork.Repository<Category, int>().GetById(categoryId);
            if (category == null)
                throw new KeyNotFoundException($"Category with ID {categoryId} not found.");
         
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };
        }

        public async Task<CategoryDto> Add(CreateCategoryDto createCategoryDto)
        {
            var existingCategory = await _unitOfWork.Repository<Category, int>().Query()
                .AnyAsync(c => c.Name.ToLower() == createCategoryDto.Name.Trim().ToLower());

            if (existingCategory)
                throw new InvalidOperationException("A category with the same name already exists.");

            var category = new Category
            {
                Name = createCategoryDto.Name,
                Description = createCategoryDto.Description
            };
          
            await _unitOfWork.Repository<Category, int>().Add(category);
            await _unitOfWork.SaveChangesAsync();
            
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };
        }

        public async Task<CategoryDto> Update(int categoryId, UpdateCategoryDto updateCategoryDto)
        {
            var category = await _unitOfWork.Repository<Category, int>().GetById(categoryId);
            if (category == null)
                throw new KeyNotFoundException($"Category with ID {categoryId} not found.");
          
            var existingCategory = await _unitOfWork.Repository<Category, int>().Query()
                .AnyAsync(c => c.Id != categoryId && c.Name.ToLower() == updateCategoryDto.Name.Trim().ToLower());
            if (existingCategory)
                throw new InvalidOperationException("A category with the same name already exists.");
            
            category.Name = updateCategoryDto.Name;
            category.Description = updateCategoryDto.Description;
            _unitOfWork.Repository<Category, int>().Update(category);
            await _unitOfWork.SaveChangesAsync();
            
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };
        }

        public async Task Delete(int id)
        {
            var category = await _unitOfWork.Repository<Category, int>().GetById(id)
                ?? throw new KeyNotFoundException($"Category with ID {id} not found.");

            var hasEvents = await _unitOfWork.Repository<Event, int>().Query()
                .AnyAsync(e => e.CategoryId == id);

            if (hasEvents)
                throw new InvalidOperationException("Cannot delete a category that has associated events.");

            category.IsDeleted = true;
            _unitOfWork.Repository<Category, int>().Update(category);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}