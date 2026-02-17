using Data.Models;
using Services.Dtos.BooksDto;

namespace Services.Services.Interfaces
{
    public interface IBooksService
    {
        Task<bool> DoesBookAlreadyExsist(AddBookDto dto, CancellationToken token);
        Task<int> AddBook(AddBookDto dto, CancellationToken token);
        Task<ShowBookDto> ShowBookById(int id, CancellationToken token);
        Task<PagedResult<ShowBooksDto>> ShowAllBooks(QueryParams queryParams, CancellationToken token);
        Task<bool> AddGenresToTheBook(AddGenreToTheBookDto dto, CancellationToken token);
        Task<bool> UpdateBook(UpdateBookDto dto, CancellationToken token);
        Task<bool> DeleteBook(int id, CancellationToken token);
        Task<List<ShowBookDto>> Search(string search, FiltersDto filters, CancellationToken token);
        Task<List<TopBookDto>> GetTop3(CancellationToken token);
        Task<List<TopBooksDto>> GetAllTopBooks(CancellationToken token);

    }
}
