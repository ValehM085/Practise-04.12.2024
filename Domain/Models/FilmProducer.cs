using Domain.Common;

namespace Domain.Models
{
    public class FilmProducer : BaseEntity
    {
        public int FilmId { get; set; }
        public Film Film { get; set; }
        public int ProducerId { get; set; }
        public Producer Producer { get; set; }
    }
}
