using AutoMapper;
using Domain.Models;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.Actor;
using Service.Services.Interfaces;
using System.Net.Http.Headers;

namespace Service.Services
{
    public class ActorService : IActorService
    {
        private readonly IActorRepository _repo;
        private readonly IMapper _mapper;

        public ActorService(IActorRepository repo,
                            IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task CreateAsync(ActorCreateDto actor)
        {
            await _repo.CreateAsync(_mapper.Map<Actor>(actor));
        }

        public async Task DeleteAsync(int id)
        {
            var findData = await _repo.GetByIdAsync(id);

            if (findData == null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);

            await _repo.DeleteAsync(id);
        }

        public async Task EditAsync(int id, ActorEditDto actor)
        {
            var existActor = await _repo.GetByIdAsync(id);

            if (existActor == null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);

            if (actor.Name is null || actor.Name == "") actor.Name = existActor.Name;
            if (actor.Surname is null || actor.Surname == "") actor.Surname = existActor.Surname;
            if (actor.Age == 0) actor.Age = existActor.Age;
            _mapper.Map(actor, existActor);

            await _repo.EditAsync(existActor);
        }

        public async Task<ICollection<ActorDto>> GetAllAsync()
        {
            return _mapper.Map<ICollection<ActorDto>>(await _repo.GetAllAsync());
        }

        public async Task<ActorDto> GetByIdAsync(int id)
        {
            var existActor = await _repo.GetByIdAsync(id);

            if (existActor == null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);

            return _mapper.Map<ActorDto>(await _repo.GetByIdAsync(id));
        }
    }
}
