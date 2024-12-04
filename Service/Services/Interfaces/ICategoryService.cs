using Service.Helpers.DTOs.Actor;
using Service.Helpers.DTOs.Category;

namespace Service.Services.Interfaces
{
    public interface ICategoryService
    {
        Task CreateAsync(CategoryCreateDto category);
        Task EditAsync(int id, CategoryEditDto category);
        Task DeleteAsync(int id);
        Task<ICollection<CategoryDto>> GetAllAsync();
        Task<CategoryDto> GetByIdAsync(int id);
    }
}
