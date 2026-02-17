using Microsoft.AspNetCore.Mvc;
using Services.Dtos;
using Services.Dtos.BooksDto;
using Services.Services.Interfaces;

namespace LibrarySol.Conrollers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController:ControllerBase
    {
        private readonly IBooksService _booksService;
        private readonly ILogger<BooksController> _logger;

        public BooksController(IBooksService booksService, ILogger<BooksController> logger)
        {
            _booksService = booksService;
            _logger = logger;
        }


        [HttpPost("add-book")]
        public async Task<IActionResult> AddBook([FromBody] AddBookDto dto, CancellationToken token)
        {
            _logger.LogInformation("Запрос на добавление книги {@dto}", dto);
            if(!ModelState.IsValid)
            {
                _logger.LogWarning("Некорректные данные для создания книги: {@ModelState}", ModelState);
                return BadRequest(ModelState);

            }
            if (await _booksService.DoesBookAlreadyExsist(dto,token))
            {
                _logger.LogWarning("Попытка добавить дубликат книги {@BookDto}", dto);
                return BadRequest("Эта книга уже добавлена");
            }
            var id = await _booksService.AddBook(dto, token);
            _logger.LogInformation("Книга успешно добавлена с Id = {Id}", id);

            return Ok(id);
        }

        [HttpGet("by-id")]
        public async Task<IActionResult> GetBookById([FromQuery] int id, CancellationToken token)
        {
            _logger.LogInformation("Запрос книги по id = {Id}", id);
            var book = await _booksService.ShowBookById(id, token); // к этому моменту мы два раза сходили за книгой
            if (book == null)
            {
                _logger.LogWarning("Книга с id = {Id} не найдена", id);
                return BadRequest("Что-то пошло не так");
            }
            return Ok(book);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllBooks([FromQuery] PaginationRequest request,CancellationToken token)
        {
            _logger.LogInformation("Запрос всех книг");
            var queryParams = request.ToQueryParams();
            var books = await _booksService.ShowAllBooks(queryParams, token);
            return Ok(books);
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateBook([FromBody] UpdateBookDto dto, CancellationToken token)
        {
            _logger.LogInformation("Запрос на обновление книги {@BookDto}", dto);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Некорректные данные для обновления книги: {@ModelState}", ModelState);
                return BadRequest(ModelState);
            }

            if (await _booksService.DoesBookAlreadyExsist(dto,token))
            {
                _logger.LogWarning("Попытка обновления книги на дубликат {@BookDto}", dto);
                return BadRequest("Такая книга уже существует. Нельзя добавить дулбикат");
            }
            if (!await _booksService.UpdateBook(dto, token))
            {
                _logger.LogWarning("Не удалось обновить книгу с Id = {Id}", dto.Id);
                return BadRequest("Что-то пошло не так");
            }

            _logger.LogInformation("Книга с Id = {Id} успешно обновлена", dto.Id);
            return Ok();
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> Delete([FromQuery] int id, CancellationToken token)
        {
            _logger.LogInformation("Запрос на удаление книги с id = {Id}", id);
            if (!await _booksService.DeleteBook(id, token))
            {
                _logger.LogWarning("Не удалось удалить книгу с id = {Id}", id);
                return BadRequest("Что-то пошло не так");
            }

            _logger.LogInformation("Книга с id = {Id} успешно удалена", id);
            return Ok("Успешно");
        }

        [HttpPost("genreToTheBook")]
        public async Task<IActionResult> AddGenresToTheBook([FromBody] AddGenreToTheBookDto dto, CancellationToken token)
        {
            _logger.LogInformation("Добавление жанров к книге {@Dto}", dto);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Некорректные данные для добавления жанров: {@ModelState}", ModelState);
                return BadRequest(ModelState);
            }
            if (!await _booksService.AddGenresToTheBook(dto, token))
            {
                _logger.LogWarning("Не удалось добавить жанры к книге {@Dto}", dto);
                return BadRequest("Что-то пошло не так");
            }
            _logger.LogInformation("Жанры успешно добавлены к книге с Id = {BookId}", dto.BookId);
            return Ok("Успешно");
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string search, [FromQuery] FiltersDto filters, CancellationToken token)
        {
            if (string.IsNullOrEmpty(search))
            {
                _logger.LogWarning("Попытка поиска с пустой поисковой строкой");
                return BadRequest("Параметр search обязателен");
            }
            _logger.LogInformation("Поиск книг: search={Search}, genres={@Genres}, years={@Years}, authors={@Authors}", search, filters.GenresId, filters.Years, filters.AuthorsId); 
            var results = await _booksService.Search(search, filters, token);
            if (results.Count == 0)
            {
                _logger.LogInformation("По запросу ничего не найдено: search={Search}", search);
                return NotFound("По вашему запросу нчиего не найдено");
            }
            return Ok(results);
        }

        [HttpGet("top-3-books")]
        public async Task<IActionResult> GetTopThreeBooks(CancellationToken token)
        {
            _logger.LogInformation("Запрос топ-3 книг");
            var topBooks = await _booksService.GetTop3(token);
            if (topBooks.Count == 0)
            {
                _logger.LogWarning("Топ-3 книги не найдены");
                return NotFound("Самые популярные книги не определены");
            }
            return Ok(topBooks);
        }

        [HttpGet("top-3-books-lists")]
        public async Task<IActionResult> GetAllTopThreeBooks(CancellationToken token)
        {
            _logger.LogInformation("Запрос топ-3 книг (со списками)");
            var topBooks = await _booksService.GetAllTopBooks(token);
            if (topBooks.Count == 0)
            {
                _logger.LogWarning("Топовые книги не найдены");
                return BadRequest("Самые популярные книги не определены");
            }
            return Ok(topBooks);
        }
    }
}
