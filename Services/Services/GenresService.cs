using AutoMapper;
using Data.Models;
using Data.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Services.Dtos.GenresDto;
using Services.Services.Interfaces;

namespace Services.Services
{
    public class GenresService:IGenresService
    {
        private readonly IMapper _mapper;
        private readonly IRepository<Genre> _genreRepository;
        private readonly ILogger<GenresService> _logger;

        public GenresService(IMapper mapper, IRepository<Genre> genreRepository, ILogger<GenresService> logger)
        { 
            _mapper = mapper;
            _genreRepository = genreRepository;
            _logger = logger;
        }

        public async Task<bool> DoesGenreAlreadyExsist(string name, CancellationToken token)
        {
            _logger.LogInformation("Проверка существования жанра с именем: {Name}", name);
            var normalizedName = name.ToLower();
            var exists = await _genreRepository.GetQuery().AnyAsync(n => n.Name.ToLower() == normalizedName, token);
            _logger.LogInformation("Жанр с именем {Name} {Status}", name, exists ? "уже существует" : "не найден");
            return exists;
        }

        public async Task<bool> AddGenre(AddGenreDto dto, CancellationToken token)
        {
            _logger.LogInformation("Добавление жанра {@dto}", dto);
            if (await DoesGenreAlreadyExsist(dto.Name, token))
            {
                _logger.LogWarning("Попытка добавить уже существующий жанр: {Name}", dto.Name);
                return false;
            }
            var genre = _mapper.Map<Genre>(dto);
            await _genreRepository.Add(genre, token);
            await _genreRepository.Save(token);

            _logger.LogInformation("Жанр успешно добавлен с Id = {Id} и Name = {Name}", genre.Id, genre.Name);
            return true;
        }


        public async Task<ShowGenreDto?> ShowGenreById(int id, CancellationToken token)
        {
            _logger.LogInformation("Получение жанра по id = {Id}", id);
            var genre = await _genreRepository.GetQuery().FirstOrDefaultAsync(i => i.Id == id, token);
            if (genre == null)
            {
                _logger.LogWarning("Жанр с id = {Id} не найден", id);
                return null;
            }
            _logger.LogInformation("Жанр с id = {Id} успешно найден", id);
            return _mapper.Map<ShowGenreDto>(genre);
        }


        public async Task<PagedResult<ShowGenreDto>> ShowAllGenres(QueryParams queryParams,CancellationToken token)
        {
            _logger.LogInformation("Получение жанров: Page {Page}, PageSize {PageSize}",
                queryParams.Page, queryParams.PageSize);
            var pagedResult = await _genreRepository.GetPagedAsync(queryParams, token);
            var items = pagedResult.Items.Select(g => new ShowGenreDto
            {
                Id = g.Id,
                Name = g.Name,
              
            }).ToList();
            _logger.LogInformation("Найдено {Count} жанров", pagedResult.TotalCount);
            return new PagedResult<ShowGenreDto>
            {
                Items = items,
                TotalCount = pagedResult.TotalCount,
                Page = pagedResult.Page,
                PageSize = pagedResult.PageSize
            };
        }


        public async Task<bool> UpdateGenre(ShowGenreDto dto, CancellationToken token)
        {
            _logger.LogInformation("Обновление жанра с id = {Id}", dto.Id);
            var genre = await _genreRepository.GetQuery().FirstOrDefaultAsync(g => g.Id == dto.Id, token);
            if (genre == null)
            {
                _logger.LogWarning("Не удалось найти жанр с id = {Id} для обновления", dto.Id);
                return false;
            }
            var isDuplicate = await _genreRepository.GetQuery()
                .AnyAsync(g => g.Id != dto.Id && g.Name == dto.Name, token);
            if (isDuplicate)
            {
                _logger.LogWarning("Попытка обновления жанра на уже существующее имя: {Name}", dto.Name);
                return false;
            }
            _mapper.Map(dto, genre);
            await _genreRepository.Save(token);
            _logger.LogInformation("Жанр с id = {Id} успешно обновлён", dto.Id);
            return true;
        }

        public async Task DeleteGenre(int id, CancellationToken token)
        {
            _logger.LogInformation("Удаление жанра с id = {Id}", id);
            await _genreRepository.Delete(id, token);
            await _genreRepository.Save(token);
            _logger.LogInformation("Жанр с id = {Id} успешно удалён", id);
        }
    }
}
