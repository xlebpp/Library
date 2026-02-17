using LibrarySol.Conrollers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Services.Dtos.BooksDto;
using Services.Services.Interfaces;

namespace Tests
{
    public class ShowTop3BooksTestcs
    {
        [Fact]
        public async Task GetTopThreeBooksReturnsOkWhenBooksAreRecieved()
        {
            var topBooks = new List<TopBookDto>
            {
                new TopBookDto { Id = 1, Title = "Book1", NumberOfLoans = 10 },
                new TopBookDto { Id = 2, Title = "Book2", NumberOfLoans = 8 },
                new TopBookDto { Id = 3, Title = "Book3", NumberOfLoans = 5 }
            };
            var mockService = new Mock<IBooksService>();
            var mockLogger = new Mock<ILogger<BooksController>>();

            var token = new CancellationToken();
            mockService.Setup(s => s.GetTop3(token)).ReturnsAsync(topBooks);

            var controller = new BooksController(mockService.Object, mockLogger.Object);
            var res = await controller.GetTopThreeBooks(token);
            var okRes = Assert.IsType<OkObjectResult>(res);
            var returnedBooks = Assert.IsAssignableFrom<List<TopBookDto>>(okRes.Value);

            Assert.Equal("Book1", returnedBooks[0].Title);
            Assert.Equal("Book2", returnedBooks[1].Title);
            Assert.Equal("Book3", returnedBooks[2].Title);

            mockService.Verify(s => s.GetTop3(token), Times.Once());
        }
    }
}
