using AutoMapper;
using Domain.Models;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.Category;
using Service.Helpers.DTOs.Film;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class FilmService : IFilmService
    {
        private readonly IFilmRepository _repo;
        private readonly IMapper _mapper;

        public FilmService(IFilmRepository repo,
                            IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task CreateAsync(FilmCreateDto film)
        {
            await _repo.CreateAsync(_mapper.Map<Film>(film));
        }

        public async Task DeleteAsync(int id)
        {
            var findData = await _repo.GetByIdAsync(id);

            if (findData == null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);

            await _repo.DeleteAsync(id);
        }

        public async Task EditAsync(int id, FilmEditDto film)
        {
            var existFilm = await _repo.GetByIdAsync(id);

            if (existFilm == null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);

            _mapper.Map(film, existFilm);

            await _repo.EditAsync(existFilm);
        }

        public async Task<ICollection<FilmDto>> GetAllAsync()
        {
            return _mapper.Map<ICollection<FilmDto>>(await _repo.GetAllAsync());
        }

        public async Task<FilmDto> GetByIdAsync(int id)
        {
            var existFilm = await _repo.GetByIdAsync(id);

            if (existFilm == null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);

            return _mapper.Map<FilmDto>(await _repo.GetByIdAsync(id));
        }
    }
}
