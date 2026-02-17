using Data.Models;
using Services.Dtos.AuthorsDtos;
using Services.Dtos.BooksDto;

namespace Services.Services.Interfaces
{
    public interface IAuthorsService
    {
        Task<int> AddAuthor(AddAuthorDto dto, CancellationToken token);
    //    Task<bool> DoesAuthorWithIdExsist(int id);
        Task<GetAuthorDto> GetAuthor(int id, CancellationToken token);
       // Task<bool> AreThereAnyAuthors();
        Task<List<GetAuthorsDto>> GetAuthorsWithNumberOfBooks(CancellationToken token);
        Task<PagedResult<ShowAuthorInBookDto>> GetListOfAuthors(QueryParams queryParams, CancellationToken token);
        Task<bool> DeleteAuthor(int id, CancellationToken token);
        Task<bool> UpdateAuthor(UpdateAuthorDto dto, CancellationToken token);
    }
}
