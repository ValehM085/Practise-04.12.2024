using Service.Helpers.DTOs.Actor;

namespace Service.Services.Interfaces
{
    public interface IActorService
    {
        Task CreateAsync(ActorCreateDto actor);
        Task EditAsync(int id, ActorEditDto actor);
        Task DeleteAsync(int id);
        Task<ICollection<ActorDto>> GetAllAsync();
        Task<ActorDto> GetByIdAsync(int id);
    }
}
