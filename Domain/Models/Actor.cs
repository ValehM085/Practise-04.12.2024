using Domain.Common;

namespace Domain.Models
{
    public class Actor : BaseEntity
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }
        public ICollection<FilmActor> FilmActors { get; set; }
    }
}
