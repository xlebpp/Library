using Microsoft.AspNetCore.Mvc;
using Services.Dtos;
using Services.Dtos.LoansDto;
using Services.Services.Interfaces;

namespace LibrarySol.Conrollers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoansController: ControllerBase
    {
        private readonly ILoansService _loansService;
        private readonly ILogger<LoansController> _logger;
        public LoansController(ILoansService loansService, ILogger<LoansController> logger)
        {
            _loansService = loansService;
            _logger = logger;
        }

        [HttpPost("issue-book")]
        public async Task<IActionResult> IssueABook([FromBody] AddLoanDto dto, CancellationToken token)
        {
            _logger.LogInformation("Запрос на выдачу книги {@LoanDto}", dto);
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Некорректные данные для выдачи книги: {@ModelState}", ModelState);
                return BadRequest(ModelState);
            }
            var loan = await _loansService.AddLoan(dto, token);
            if (!loan)
            {
                _logger.LogWarning("Не удалось выдать книгу с Id = {BookId} читателю {Reader}", dto.BookId, dto.ReaderName);
                return BadRequest("Невозможно выдать книгу");
            }
            _logger.LogInformation("Книга с Id = {BookId} успешно выдана читателю {Reader}", dto.BookId, dto.ReaderName);
            return Ok("Успешно!");
        }

        [HttpPut("give-the-book-back")]
        public async Task<IActionResult> GiveTheBookBack([FromQuery] int id, CancellationToken token)
        {
            _logger.LogInformation("Запрос на возврат книги по займу Id = {LoanId}", id);
            var res = await _loansService.ReturnBook(id, token);
            if (!res)
            {
                _logger.LogWarning("Не удалось вернуть книгу по займу Id = {LoanId}", id);
                return BadRequest("Не удалось вернуть книгу");
            }
            _logger.LogInformation("Книга по займу Id = {LoanId} успешно возвращена", id);
            return Ok("Успешно!");
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActiveLoans([FromQuery] PaginationRequest request,CancellationToken token)
        {
            _logger.LogInformation("Запрос активных займов");
            var queryParams = request.ToQueryParams();
            var active = await _loansService.ShowActiveLoans(queryParams,token);
            if (active.Items.Count==0)
            {
                _logger.LogInformation("Активных займов не найдено");
                return NotFound("Ни одной активной выдачи. Все книги на месте");
            }
            return Ok(active);
        }

        [HttpGet("readers")]
        public async Task<IActionResult> GetReadersWithMoreThenNumberOfLoans([FromQuery] int number, CancellationToken token)
        {
            _logger.LogInformation("Запрос читателей с более чем {Number} книгами", number);
            var readers = await _loansService.GetReadersWithTheNumberOfBooks(number, token);
            if(readers.Count == 0)
            {
                _logger.LogInformation("Читатели с более чем {Number} книгами не найдены", number);
                return NotFound("Такие читатели не найдены");
            }
            return Ok(readers);
        }

        [HttpGet("loans-of-the-book")]
        public async Task<IActionResult> GetLoansOfTheBook([FromQuery] int id, CancellationToken token)
        {
            _logger.LogInformation("Запрос займов книги с Id = {BookId}", id);
            var loans = await _loansService.GetLoansOfTheBook(id,token);
            if (loans.Count == 0)
            {
                _logger.LogInformation("Займов книги с Id = {BookId} не найдено", id);
                return NotFound("Данную книгу еще не брали");
            }
            return Ok(loans);
        }
    }
}
