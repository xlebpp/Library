using Services.Dtos.AuthorsDtos;
namespace Services.Dtos.BooksDto
{
    public class ShowBooksDto
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required ShowAuthorInBookDto Author { get; set; }
    }
}
