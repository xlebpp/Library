using Data.Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Data.Repository;
using Services.Dtos.AuthorsDtos;
using Microsoft.Extensions.Logging;
using Services.Services.Interfaces;

namespace Services.Services
{
    public class AuthorsService: IAuthorsService
    {
        private readonly IRepository<Author> _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<AuthorsService> _logger;
        public AuthorsService(IRepository<Author> repository, IMapper mapper, ILogger<AuthorsService> logger)
        { 
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<int> AddAuthor(AddAuthorDto dto, CancellationToken token)
        {
            _logger.LogInformation("Создание автора:{@dto}", dto);

            ValidateAuthor(dto);
            var author = _mapper.Map<Author>(dto);
            await _repository.Add(author, token);
            await _repository.Save(token);

            _logger.LogInformation("Автор создан. Id = {id}", author.Id);
            return author.Id;
        }


        public async Task<GetAuthorDto> GetAuthor(int id, CancellationToken token)// странно смотрится прокидывать книги, доставать дркгие книги, и возвращать прокинутые
        {
            _logger.LogInformation("Получение автора: {id}", id);
            var author = await _repository.GetQuery()
                .Include(a=>a.Books)
                .FirstOrDefaultAsync(i=>i.Id == id, token);
           if(author == null)
            {
                _logger.LogWarning("Автор c id = {id} не найден", id);
                return null;
            }
            return _mapper.Map<GetAuthorDto>(author);
        }

        public async Task<List<GetAuthorsDto>> GetAuthorsWithNumberOfBooks(CancellationToken token)
        {
            _logger.LogInformation("Получение всех авторов с количесвтом их книг");

            var query = _repository.GetQuery();
            var authors = await _repository.
                GetQuery()
                .Select(a => new GetAuthorsDto
                {
                    Id = a.Id,
                    FullName = a.FullName,
                    BirthYear = a.BirthYear,
                    NumberOfBooks = a.Books != null ? a.Books.Count() : 0
                }).ToListAsync(token);
            CheckReturnedAuthorsForLogger(authors.Count);
            return authors;
        }

        public async Task<PagedResult<ShowAuthorInBookDto>> GetListOfAuthors(QueryParams queryParams, CancellationToken token)
        {
            _logger.LogInformation("Получение авторов: Page {Page}, PageSize {PageSize}",
                queryParams.Page, queryParams.PageSize);

            var pagedResult = await _repository.GetPagedAsync(queryParams, token);
            var items = pagedResult.Items.Select(a => new ShowAuthorInBookDto
            {
                Id = a.Id,
                FullName = a.FullName
            }).ToList();

            CheckReturnedAuthorsForLogger(items.Count);
            return new PagedResult<ShowAuthorInBookDto>
            {
                Items = items,
                TotalCount = pagedResult.TotalCount,
                Page = pagedResult.Page,
                PageSize = pagedResult.PageSize
            };
        }

        private void CheckReturnedAuthorsForLogger(int authors)
        {
            if (authors == 0)
            {
                _logger.LogInformation("Не было получено ни одного автора");
            }
            else
            {
                _logger.LogInformation("Авторы получены ({numb})", authors);
            }
        }

        public async Task<bool> DeleteAuthor(int id, CancellationToken token)
        {
            _logger.LogInformation("Удаление автора: {id}", id);
            await _repository.Delete(id, token);
            await _repository.Save(token);
            return true;
        }


        public async Task<bool> UpdateAuthor(UpdateAuthorDto dto, CancellationToken token)
        {
            _logger.LogInformation("Обновление автора: {@dto}", dto);

            var author = await _repository.GetQuery()
                .FirstOrDefaultAsync(a => a.Id == dto.Id, token); // дваждый ходим за автором
            if (author == null)
            {
                _logger.LogWarning("Автор для обновления c id = {id} не найден", dto.Id);
                return false;
            }
            ValidateAuthor(dto);

            _mapper.Map(dto,author);
            await _repository.Save(token);
            return true;
        }
        private static void ValidateAuthor(AddAuthorDto dto)
        {
            if (dto.BirthYear >= DateTime.Now.Year)
                throw new Exception("Год рождения не может быть >= текущему");
        }
    }
}
