using Services.Dtos.AuthorsDtos;
using Services.Dtos.GenresDto;

namespace Services.Dtos.BooksDto
{
    public class TopBookDto:ShowBookInMasterDto
    {
        public int NumberOfLoans { get; set; }
        public ShowAuthorInBookDto Author { get; set; }
        public  List<ShowGenreDto> Genres { get; set; }
            
    }
}
