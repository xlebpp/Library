using Microsoft.AspNetCore.Mvc;
using Services.Dtos;
using Services.Dtos.AuthorsDtos;
using Services.Services.Interfaces;
namespace LibrarySol.Conrollers
{
    [ApiController]
    [Route("api/[controller]")]//общий роут для контроллера, чтобы не указывать каждый раз на методах 
    public class AuthorsController: ControllerBase
    {
        private readonly IAuthorsService _authorsService;
        private readonly ILogger<AuthorsController> _logger;
        public AuthorsController(IAuthorsService authorsService, ILogger<AuthorsController> logger)
        {
            _authorsService = authorsService;
            _logger = logger;
        }
        [HttpPost("add")]
        public async Task<IActionResult> AddAuthor([FromBody] AddAuthorDto dto, CancellationToken token)
        {
            _logger.LogInformation("Запрос на добавление автора: {@AuthorDto}", dto);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Некорректные данные для создания автора: {@ModelState}", ModelState);
                return BadRequest(ModelState); 
            }
            try
            {
                var id = await _authorsService.AddAuthor(dto, token);
                _logger.LogInformation("Автор успешно добавлен с Id = {Id}", id);
                return Ok(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении автора: {@AuthorDto}", dto);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }
        [HttpGet("byId")]
        public async Task<IActionResult> GetAuthorById([FromQuery] int id, CancellationToken token)// мастер? //models
        {
            _logger.LogInformation("Запрос автора по id = {Id}", id);
            var author = await _authorsService.GetAuthor(id, token);
            if(author == null)
            {
                _logger.LogWarning("Автор с id = {Id} не найден", id);
                return NotFound("Автор не найден");
            }
            return Ok(author);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetListOfAuthors([FromQuery] PaginationRequest request, CancellationToken token)
        {
            _logger.LogInformation("Запрос списка всех авторов");
            var queryParams = request.ToQueryParams();
            var authors = await _authorsService.GetListOfAuthors(queryParams, token);
            return Ok(authors);
        }

        [HttpGet("withBooksCount")]
        public async Task<IActionResult> GetAuthorsWithNumberOfBooks(CancellationToken token)
        {
            _logger.LogInformation("Запрос авторов с количеством книг");
            var authors = await _authorsService.GetAuthorsWithNumberOfBooks(token);
            return Ok(authors);
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateAuthor([FromBody] UpdateAuthorDto dto, CancellationToken token)
        {
            _logger.LogInformation("Запрос на обновление автора с id = {Id}", dto.Id);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Некорректные данные для обновления автора: {@ModelState}", ModelState);
                return BadRequest(ModelState);
            }
            var updated = await _authorsService.UpdateAuthor(dto, token);
            if (!updated)
            {
                _logger.LogWarning("Не удалось обновить автора с id = {Id}", dto.Id);
                return BadRequest("Что-то пошло не так");
            }

            _logger.LogInformation("Автор с id = {Id} успешно обновлён", dto.Id);
            return Ok("Успешно");
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteAuthor([FromQuery] int id, CancellationToken token)
        {
            _logger.LogInformation("Запрос на удаление автора с id = {Id}", id);

            var deleted = await _authorsService.DeleteAuthor(id, token);
            if (!deleted)
            {
                _logger.LogWarning("Не удалось удалить автора с id = {Id}", id);
                return BadRequest("Что-то пошло не так");
            }

            _logger.LogInformation("Автор с id = {Id} успешно удалён", id);
            return Ok("Успешно");
        }
    }
}
