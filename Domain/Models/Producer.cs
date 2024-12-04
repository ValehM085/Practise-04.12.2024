using Domain.Common;

namespace Domain.Models
{
    public class Producer : BaseEntity
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }
        public ICollection<FilmProducer> FilmProducers { get; set; }
    }
}
