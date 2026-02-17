using Services.Dtos.BooksDto;

namespace Services.Dtos.AuthorsDtos
{
    public class GetAuthorDto:AddAuthorDto
    {
        public int Id { get; set; }
        public required List<ShowBookInMasterDto> Books { get; set; }
    }
}
