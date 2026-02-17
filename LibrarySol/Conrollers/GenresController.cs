using Microsoft.AspNetCore.Mvc;
using Services.Dtos;
using Services.Dtos.GenresDto;
using Services.Services.Interfaces;
namespace LibrarySol.Conrollers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GenresController:ControllerBase
    {
        private readonly IGenresService _genresService;
        private readonly ILogger<GenresController> _logger;
        public GenresController(IGenresService genresService, ILogger<GenresController> logger)
        {
            _genresService = genresService;
            _logger = logger;
        }


        [HttpPost("add-genre")]
        public async Task<IActionResult> AddGenre([FromBody] AddGenreDto dto, CancellationToken token)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Некорректные данные для жанра: {@ModelState}", ModelState);
                return BadRequest(ModelState);
            }
            if (!await _genresService.AddGenre(dto, token))
            {
                _logger.LogWarning("Попытка добавить уже существующий жанр: {Name}", dto.Name);
                return BadRequest("Такой жанр уже существует");
            }
            _logger.LogInformation("Жанр успешно добавлен: {Name}", dto.Name);
            return Ok("Успешно!");
        }

        [HttpGet("byId")]
        public async Task<IActionResult> GetGenreById([FromQuery] int id, CancellationToken token)
        {
            _logger.LogInformation("Запрос жанра по id = {Id}", id);
            var genre = await _genresService.ShowGenreById(id, token);
            if (genre == null)
            {
                _logger.LogWarning("Жанр с id = {Id} не найден", id);
                return NotFound("Жанр не найден");
            }
            return Ok(genre);
        }

        [HttpGet("all-genres")]
        public async Task<IActionResult> GetAllGenres([FromQuery] PaginationRequest request, CancellationToken token)
        {
            _logger.LogInformation("Запрос всех жанров");
            var queryParams = request.ToQueryParams();
            var genres = await _genresService.ShowAllGenres(queryParams, token);
            return Ok(genres);
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateGenre([FromBody] ShowGenreDto dto, CancellationToken token)
        {
            _logger.LogInformation("Запрос на обновление жанра {@GenreDto}", dto);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Некорректные данные для обновления жанра: {@ModelState}", ModelState);
                return BadRequest(ModelState);
            }
      
            if(!await _genresService.UpdateGenre(dto, token))
            {
                _logger.LogWarning("Не удалось обновить жанр с id = {Id}", dto.Id);
                return BadRequest("Что-то пошло не так");
            }
            _logger.LogInformation("Жанр с id = {Id} успешно обновлён", dto.Id);
            return Ok();
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteGenre([FromQuery] int id, CancellationToken token)
        {
            _logger.LogInformation("Запрос на удаление жанра с id = {Id}", id);
            await _genresService.DeleteGenre(id, token);
            _logger.LogInformation("Жанр с id = {Id} успешно удалён", id);
            return Ok("Успешно");
        }
    }
}
