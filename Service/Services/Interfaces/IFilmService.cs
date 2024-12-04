using Service.Helpers.DTOs.Category;
using Service.Helpers.DTOs.Film;

namespace Service.Services.Interfaces
{
    public interface IFilmService
    {
        Task CreateAsync(FilmCreateDto film);
        Task EditAsync(int id, FilmEditDto film);
        Task DeleteAsync(int id);
        Task<ICollection<FilmDto>> GetAllAsync();
        Task<FilmDto> GetByIdAsync(int id);
    }
}
