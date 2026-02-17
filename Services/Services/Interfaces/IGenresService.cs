using Data.Models;
using Services.Dtos.GenresDto;

namespace Services.Services.Interfaces
{
    public interface IGenresService
    {
        Task<bool> DoesGenreAlreadyExsist(string name, CancellationToken token);
        Task<bool> AddGenre(AddGenreDto dto, CancellationToken token);
        Task<ShowGenreDto?> ShowGenreById(int id, CancellationToken token);
        Task<PagedResult<ShowGenreDto>> ShowAllGenres(QueryParams queryParams, CancellationToken token);
        Task<bool> UpdateGenre(ShowGenreDto dto, CancellationToken token);
        Task DeleteGenre(int id, CancellationToken token);
    }
}
