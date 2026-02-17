namespace Services.Dtos.BooksDto
{
    public class ShowBookInMasterDto
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public int PublishYear { get; set; }
    }
}
