namespace Services.Dtos.BooksDto
{
    public class FiltersDto
    {
        public List<int>? GenresId {  get; set; }
        public List<int>? Years { get; set; }
        public List<int>? AuthorsId { get; set; }
    }
}
