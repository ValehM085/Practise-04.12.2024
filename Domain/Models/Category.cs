using Domain.Common;

namespace Domain.Models
{
    public class Category : BaseEntity
    {
        public string Name { get; set; }
        public ICollection<FilmCategory> FilmCategories { get; set; }
    }
}
