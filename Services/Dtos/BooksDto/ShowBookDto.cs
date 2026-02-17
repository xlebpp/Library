using Services.Dtos.AuthorsDtos;
using Services.Dtos.GenresDto;

namespace Services.Dtos.BooksDto
{
    public class ShowBookDto:ShowBookInMasterDto
    {
        public required ShowAuthorInBookDto Author { get; set; }
        public List<ShowGenreDto> Genres { get; set; }
    }
}
