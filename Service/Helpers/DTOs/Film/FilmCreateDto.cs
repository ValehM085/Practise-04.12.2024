namespace Service.Helpers.DTOs.Film
{
    public class FilmCreateDto
    {
        public string Name { get; set; }
        public int Year { get; set; }
        public List<int> ActorIds { get; set; }
        public List<int> CategoryIds { get; set; }
        public List<int> ProducerIds { get; set; }

    }
}
