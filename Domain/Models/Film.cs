using Domain.Common;

namespace Domain.Models
{
    public class Film : BaseEntity
    {
        public string Name { get; set; }
        public int Year { get; set; }
        public ICollection<FilmActor> filmActors { get; set; }
        public ICollection<FilmCategory> FilmCategories { get; set; }
        public ICollection<FilmProducer> FilmProducers { get; set; }
    }
}
