using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.Models;
using Data.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Services.Dtos.AuthorsDtos;
using Services.Dtos.BooksDto;
using Services.Dtos.GenresDto;
using Services.Dtos.LoansDto;
using Services.Services.Interfaces;

namespace Services.Services
{
    public class LoansService: ILoansService
    {
        private readonly IRepository<Loan> _loanRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<LoansService> _logger;

        public LoansService( IRepository<Loan> loanRepository, IMapper mapper, ILogger<LoansService> logger)
        {
            _loanRepository = loanRepository;
            _mapper = mapper;
            _logger = logger;
        }
        

        public async Task<bool> AddLoan(AddLoanDto dto, CancellationToken token)
        {
            _logger.LogInformation("Запрос на выдачу книги. {@LoanDto}", dto);
            var alreadyLoaned = await _loanRepository.GetQuery()
                .AnyAsync(i => i.BookId == dto.BookId && i.ReturnDate == null, token);
            if (alreadyLoaned)
            {
                _logger.LogWarning("Книга с Id = {BookId} уже выдана", dto.BookId);
                return false;
            }
            await _loanRepository.Add(_mapper.Map<Loan>(dto), token);
            await _loanRepository.Save(token);
            _logger.LogInformation("Книга с Id = {BookId} успешно выдана читателю {Reader}", dto.BookId, dto.ReaderName);
            return true;
        }


        public async Task<bool> ReturnBook(int id, CancellationToken token)
        {
            _logger.LogInformation("Возврат книги по Id займа = {LoanId}", id);
            var loan = await _loanRepository
                .GetQuery()
                .FirstOrDefaultAsync(i => i.Id == id, token);
            if (loan == null)
            {
                _logger.LogWarning("Заем с Id = {LoanId} не найден", id);
                return false;
            }
            if (loan.ReturnDate != null)
            {
                _logger.LogWarning("Книга по займу Id = {LoanId} уже возвращена", id);
                return false;
            }
            loan.ReturnDate = DateTime.UtcNow;
            await _loanRepository.Save(token);
            _logger.LogInformation("Книга по займу Id = {LoanId} успешно возвращена", id);
            return true; 
        }

        public async Task<PagedResult<ShowActiveLoanDto>> ShowActiveLoans(QueryParams queryParams,CancellationToken token)
        {
            _logger.LogInformation("Получение активных займов: Page {Page}, PageSize {PageSize}",
                queryParams.Page, queryParams.PageSize);
            var query = _loanRepository.GetQuery()
                .Where(l => l.ReturnDate == null);
            query = ApplyLoanSorting(query, queryParams);
            var totalCount = await query.CountAsync(token);
            var items = await query
                .Skip(queryParams.Skip)
                .Take(queryParams.Take)
                .Select(l => new ShowActiveLoanDto
                {
                    Id = l.Id,
                    ReaderName = l.ReaderName,
                    LoanDate = l.LoanDate,
                    Book = new ShowBookDto
                    {
                        Id = l.Book.Id,
                        Title = l.Book.Title,
                        PublishYear = l.Book.PublishYear,
                        Author = new ShowAuthorInBookDto
                        {
                            Id = l.Book.Author.Id,
                            FullName = l.Book.Author.FullName
                        },
                        Genres = l.Book.Genres.Select(g => new ShowGenreDto
                        {
                            Id = g.Id,
                            Name = g.Name
                        }).ToList()
                    }
                })
                .ToListAsync(token);

            _logger.LogInformation("Найдено {Count} активных займов", totalCount);
            return new PagedResult<ShowActiveLoanDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = queryParams.Page,
                PageSize = queryParams.PageSize
            };
        }
        private IQueryable<Loan> ApplyLoanSorting(
            IQueryable<Loan> query,
            QueryParams queryParams)
        {
            return queryParams.SortBy?.ToLower() switch
            {
                "id" => queryParams.SortDirection == "desc"
                    ? query.OrderByDescending(x => x.Id)
                    : query.OrderBy(x => x.Id),

                "loandate" => queryParams.SortDirection == "desc"
                    ? query.OrderByDescending(x => x.LoanDate)
                    : query.OrderBy(x => x.LoanDate),

                "readername" => queryParams.SortDirection == "desc"
                    ? query.OrderByDescending(x => x.ReaderName)
                    : query.OrderBy(x => x.ReaderName),

                _ => query.OrderBy(x => x.Id)
            };
        }


        public async Task<List<ReaderDto>> GetReadersWithTheNumberOfBooks(int numbOfBooks, CancellationToken token)
        {
            _logger.LogInformation("Получение читателей с более чем {N} книгами", numbOfBooks);
            var readers = await _loanRepository.GetQuery()
                .GroupBy(l => l.ReaderName)
                .Select(g => new ReaderDto
                {
                    Name = g.Key,
                    TotalBooks = g.Count()
                })
                .Where(c => c.TotalBooks > numbOfBooks)
                .ToListAsync(token);

            _logger.LogInformation("Найдено {Count} читателей с более чем {N} книгами", readers.Count, numbOfBooks);
            return readers;
        }

        public async Task<List<LoansOfTheBookDto>> GetLoansOfTheBook(int bookId, CancellationToken token)
        {
            _logger.LogInformation("Получение всех займов книги с Id = {BookId}", bookId);
            var loans = await _loanRepository
                .GetQuery()
                .Where(b => b.BookId == bookId)
                .ProjectTo<LoansOfTheBookDto>(_mapper.ConfigurationProvider)
                .ToListAsync(token);

            _logger.LogInformation("Найдено {Count} займов книги с Id = {BookId}", loans.Count, bookId);
            return loans;
        }
    }
}
