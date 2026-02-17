namespace Services.Dtos.BooksDto
{
    public class AddGenreToTheBookDto
    {
        public int BookId { get; set; }
        public required List<int> GenresId { get; set; }
    }
}
