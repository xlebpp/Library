namespace Services.Dtos.BooksDto
{
    public class UpdateBookDto:AddBookDto
    {
        public int Id { get; set; }
        public required List<int> GenresId { get; set; } = [];
    }
}
