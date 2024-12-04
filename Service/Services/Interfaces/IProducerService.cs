using Service.Helpers.DTOs.Category;
using Service.Helpers.DTOs.Producer;

namespace Service.Services.Interfaces
{
    public interface IProducerService
    {
        Task CreateAsync(ProducerCreateDto producer);
        Task EditAsync(int id, ProducerEditDto producer);
        Task DeleteAsync(int id);
        Task<ICollection<ProducerDto>> GetAllAsync();
        Task<ProducerDto> GetByIdAsync(int id);
    }
}
