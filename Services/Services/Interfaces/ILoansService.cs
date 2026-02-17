using Data.Models;
using Services.Dtos.LoansDto;

namespace Services.Services.Interfaces
{
    public interface ILoansService
    {
        Task<bool> AddLoan(AddLoanDto dto, CancellationToken token);
        Task<bool> ReturnBook(int id, CancellationToken token);
        Task<PagedResult<ShowActiveLoanDto>> ShowActiveLoans(QueryParams queryParams, CancellationToken token);
        Task<List<ReaderDto>> GetReadersWithTheNumberOfBooks(int numbOfBooks, CancellationToken token);
        Task<List<LoansOfTheBookDto>> GetLoansOfTheBook(int bookId, CancellationToken token);
    }
}
