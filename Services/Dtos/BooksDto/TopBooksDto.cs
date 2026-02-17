namespace Services.Dtos.BooksDto
{
    public class TopBooksDto
    {
        public int Place {  get; set; }
        public int NuberOfLoans { get; set; }
        public required List<ShowBooksDto> Books { get; set; }
    }
}
