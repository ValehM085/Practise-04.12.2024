using AutoMapper;
using Domain.Models;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.Category;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repo;
        private readonly IMapper _mapper;

        public CategoryService(ICategoryRepository repo,
                            IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task CreateAsync(CategoryCreateDto category)
        {
            await _repo.CreateAsync(_mapper.Map<Category>(category));
        }

        public async Task DeleteAsync(int id)
        {
            var findData = await _repo.GetByIdAsync(id);

            if (findData == null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);

            await _repo.DeleteAsync(id);
        }

        public async Task EditAsync(int id, CategoryEditDto category)
        {
            var existCategory = await _repo.GetByIdAsync(id);

            if (existCategory == null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);

            if (category.Name is null || category.Name == "") category.Name = existCategory.Name;
            _mapper.Map(category, existCategory);

            await _repo.EditAsync(existCategory);
        }

        public async Task<ICollection<CategoryDto>> GetAllAsync()
        {
            return _mapper.Map<ICollection<CategoryDto>>(await _repo.GetAllAsync());
        }

        public async Task<CategoryDto> GetByIdAsync(int id)
        {
            var existCategory = await _repo.GetByIdAsync(id);

            if (existCategory == null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);

            return _mapper.Map<CategoryDto>(await _repo.GetByIdAsync(id));
        }
    }
}
