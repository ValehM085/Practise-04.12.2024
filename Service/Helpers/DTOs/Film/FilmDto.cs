namespace Service.Helpers.DTOs.Film
{
    public class FilmDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Year { get; set; }
        public List<string> ActorNames { get; set; }
        public List<string> CategoryNames { get; set; }
        public List<string> ProducerNames { get; set; }
    }
}
