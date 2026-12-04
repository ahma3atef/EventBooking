
using EventBooking.Application.DTOs.Categories;

namespace EventBooking.Application.Interfaces.Services
{
    public interface ICategoryService
    {
        Task<IReadOnlyList<CategoryDto>> GetAll();
        Task<CategoryDto> GetById(int categoryId);
        Task<CategoryDto> Add(CreateCategoryDto createCategoryDto);
        Task<CategoryDto> Update(int categoryId, UpdateCategoryDto updateCategoryDto);
        Task Delete(int categoryId);
    }
}
