using AutoMapper;
using Domain.Models;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.Producer;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class ProducerService : IProducerService
    {
        private readonly IProducerRepository _repo;
        private readonly IMapper _mapper;

        public ProducerService(IProducerRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task CreateAsync(ProducerCreateDto producer)
        {
            await _repo.CreateAsync(_mapper.Map<Producer>(producer));
        }

        public async Task DeleteAsync(int id)
        {
            var findData = await _repo.GetByIdAsync(id);

            if (findData == null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);

            await _repo.DeleteAsync(id);
        }

        public async Task EditAsync(int id, ProducerEditDto producer)
        {
            var existProducer = await _repo.GetByIdAsync(id);

            if (existProducer == null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);

            if (producer.Name is null || producer.Name == "") producer.Name = existProducer.Name;
            if (producer.Surname is null || producer.Surname == "") producer.Surname = existProducer.Surname;
            if (producer.Age == 0) producer.Age = existProducer.Age;

            _mapper.Map(producer, existProducer);

            await _repo.EditAsync(existProducer);
        }

        public async Task<ICollection<ProducerDto>> GetAllAsync()
        {
            return _mapper.Map<ICollection<ProducerDto>>(await _repo.GetAllAsync());
        }

        public async Task<ProducerDto> GetByIdAsync(int id)
        {
            var existProducer = await _repo.GetByIdAsync(id);

            if (existProducer == null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);

            return _mapper.Map<ProducerDto>(existProducer);
        }
    }
}
