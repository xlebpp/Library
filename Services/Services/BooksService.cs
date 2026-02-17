using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.Models;
using Data.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Services.Dtos.BooksDto;
using Services.Services.Interfaces;

namespace Services.Services
{
    public class BooksService : IBooksService
    {
        private readonly IRepository<Book> _bookRepository;
        private readonly IMapper _mapper;
        private readonly IRepository<Genre> _genreRepository;
        private readonly IRepository<Loan> _loanRepository;
        private readonly IRepository<Author> _authorRepository;
        private readonly ILogger<BooksService> _logger;


        public BooksService(IRepository<Book> repository, IMapper mapper, IRepository<Genre> genreRepository, IRepository<Loan> loanRepository, IRepository<Author> authorRepository, ILogger<BooksService> logger)
        {
            _bookRepository = repository;
            _mapper = mapper;
            _genreRepository = genreRepository;
            _loanRepository = loanRepository;
            _authorRepository = authorRepository;
            _logger = logger;
        }

        public async Task<bool> DoesBookAlreadyExsist(AddBookDto dto, CancellationToken token)
        {
            return await _bookRepository.GetQuery()
                .AnyAsync(i =>
                i.PublishYear == dto.PublishYear &&
                i.AuthorId == dto.AuthorId &&
                i.Title == dto.Title,token);
        }

        public async Task<int> AddBook(AddBookDto dto, CancellationToken token)
        {
            _logger.LogInformation("Добавление книги: {@dto}", dto);

            await ValidateBook(dto, token);
            var book = _mapper.Map<Book>(dto);
            await _bookRepository.Add(book, token);
            await _bookRepository.Save(token);

            _logger.LogInformation("Книга добавлена с Id = {Id}", book.Id);
            return book.Id;
        }

        public async Task<ShowBookDto> ShowBookById(int id, CancellationToken token)
        {
            _logger.LogInformation("Получение книги по id = {id}", id);

            var bookEntity = await _bookRepository.GetQuery()
                .Include(b => b.Genres)
                .Include(b => b.Author)
                .FirstOrDefaultAsync(b => b.Id == id, token);

            if (bookEntity == null)
            {
                _logger.LogWarning("Книга с id = {id} не найдена", id);
                throw new KeyNotFoundException("Книга не найдена");
            }
            return _mapper.Map<ShowBookDto>(bookEntity);
        }


        public async Task<PagedResult<ShowBooksDto>> ShowAllBooks(QueryParams queryParams, CancellationToken token)
        {
            _logger.LogInformation("Получение всех книг");
            var pagedBooks = await _bookRepository.GetPagedAsync(queryParams, token, new[] { "Author" });
            var dtoItems = _mapper.Map<List<ShowBooksDto>>(pagedBooks.Items);
            return new PagedResult<ShowBooksDto>
            {
                Items = dtoItems,
                TotalCount = pagedBooks.TotalCount,
                Page = pagedBooks.Page,
                PageSize = pagedBooks.PageSize
            };
        }

        public async Task<bool> AddGenresToTheBook(AddGenreToTheBookDto dto, CancellationToken token)
        {
            _logger.LogInformation("Добавление жанров книге c id = {id}", dto.BookId);
            var book = await _bookRepository.GetQuery()
                .Include(g => g.Genres)
                .FirstOrDefaultAsync(g => g.Id == dto.BookId, token);
            if (book == null)
            {
                _logger.LogWarning("Книга с id = {id} не найдена", dto.BookId);
                return false;
            }
            var genres = await _genreRepository.GetQuery()
                .Where(g => dto.GenresId.Contains(g.Id))
                .ToListAsync(token);
            foreach (var genre in genres)
            {
                if (!book.Genres.Contains(genre))
                {
                    book.Genres.Add(genre);
                }
            }
            await _bookRepository.Save(token);
            _logger.LogInformation("Жанры добавлены");
            return true;
        }

        private async Task UpdateBookGenres(Book book,List<int> newGenreIds)
        {
            _logger.LogInformation("Обновление жанров книги c id = {id}", book.Id);
            var genres = await _genreRepository
                .GetQuery()
                .Where(g => newGenreIds.Contains(g.Id))
                .ToListAsync();
            book.Genres = genres;
        }

        public async Task<bool> UpdateBook(UpdateBookDto dto, CancellationToken token)
        {
            _logger.LogInformation("Обновление книги: {@dto}", dto);
            var book = await _bookRepository
                .GetQuery()
                .Include(g => g.Genres)
                .FirstOrDefaultAsync(g => g.Id == dto.Id, token);
            if (book == null)
            {
                _logger.LogWarning("Книга с id = {id} не найдена", dto.Id);
                return false;
            }
            await ValidateBook(dto, token);
            _mapper.Map(dto, book);

            await UpdateBookGenres(book, dto.GenresId);
            await _bookRepository.Save(token);
            return true;
        }


        public async Task<bool> DeleteBook(int id, CancellationToken token)
        {
            _logger.LogInformation("Удаление книги с id = {id}", id);
            if (await _loanRepository.GetQuery().AnyAsync(l=>l.BookId==id && l.ReturnDate == null, token))
            {
                _logger.LogWarning("Попытка удаления книги с id = {id} с активным займом", id);
                return false;
            }
            await _bookRepository.Delete(id,token);
            await _bookRepository.Save(token);
            return true;
        }

        public async Task<List<ShowBookDto>> Search(string search, FiltersDto filters, CancellationToken token)
        {
            _logger.LogInformation("Поиск {@search} ", search);
            var books = _bookRepository
                .GetQuery()
                .Include(i => i.Genres)
                .Include(a => a.Author)
                .Where(n => EF.Functions.ILike(n.Title, $"%{search}%"));

            if (filters.GenresId != null && filters.GenresId.Count != 0)
            {
                _logger.LogInformation("Поиск с фильтром {@genres} ", filters.GenresId);
                books = books.Where(b => b.Genres.Any(g => filters.GenresId.Contains(g.Id)));
            }
            if (filters.Years != null && filters.Years.Count != 0)
            {
                _logger.LogInformation("Поиск с фильтром {@years} ", filters.Years);
                books = books.Where(y => filters.Years.Contains(y.PublishYear));
            }
            if(filters.AuthorsId!= null && filters.AuthorsId.Count!=0)
            {
                _logger.LogInformation("Поиск с фильтром {@authors} ", filters.AuthorsId);
                books = books.Where(a=> filters.AuthorsId.Contains(a.AuthorId));
            }
            var result = await books
                .ProjectTo<ShowBookDto>(_mapper.ConfigurationProvider)
                .ToListAsync(token);
            _logger.LogInformation("Поиск завершен. Найдено книг: {@result}", result.Count);
            return result;
        }

        public async Task<List<TopBookDto>> GetTop3(CancellationToken token)
        {
            _logger.LogInformation("Получение топа 3");
            return await _bookRepository
                .GetQuery()
                .OrderByDescending(b => b.Loans.Count)
                .Take(3)
                .ProjectTo<TopBookDto>(_mapper.ConfigurationProvider)
                .ToListAsync(token); 
        }
        public async Task<List<TopBooksDto>> GetAllTopBooks(CancellationToken token)
        {
            _logger.LogInformation("Получение топа 3 со списками");
            var stats = await _bookRepository.GetQuery()
                .Include(b=>b.Author)
                .Select(b => new
                {
                    Book = b,
                    NumbOfLoans = b.Loans.Count()
                }).ToListAsync(token);
            var groups = stats
                .GroupBy(x=>x.NumbOfLoans)
                .OrderByDescending(g=>g.Key)
                .Take(3)
                .Select((g, index) => new TopBooksDto
                {   
                    Place = index + 1,
                    NuberOfLoans = g.Key,
                    Books = g.Select(b => 
                    _mapper.Map<ShowBooksDto>(b.Book)).ToList()
                }).ToList();

            return groups;
        }
        
        private async Task ValidateBook(AddBookDto book, CancellationToken token)
        {
            var author = await _authorRepository.GetById(book.AuthorId, token) ?? throw new Exception("Автор с таким ID не существует");
            if (book.PublishYear == 0)
            {
                throw new Exception("Год не должен быть равен 0");
            }
            if (book.PublishYear<= author.BirthYear)
            {
                throw new Exception("Год публикации книги не может быть раньше года рождения автора");
            }
        }
    }     
}
