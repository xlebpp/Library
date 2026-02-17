using Moq;
using Microsoft.AspNetCore.Mvc;
using LibrarySol.Conrollers;
using Services.Dtos.BooksDto;
using Microsoft.Extensions.Logging;
using Services.Services.Interfaces;

namespace Tests
{
    public class BooksAddControllerTests
    {
        [Fact]
        public async Task AddBookReurnsOkWhenBookAdded()
        {
            var dto = new AddBookDto
            {
                Title = "Title",
                AuthorId = 1,
                PublishYear = 2001
            };
            var mockLogger = new Mock<ILogger<BooksController>>();

            var mockService = new Mock<IBooksService>();
            var token = new CancellationToken();
            mockService.Setup(s => s.DoesBookAlreadyExsist(dto, token)).ReturnsAsync(false);
            mockService.Setup(s => s.AddBook(dto, token)).ReturnsAsync(2);

            var controller = new BooksController(mockService.Object, mockLogger.Object);
            var result = await controller.AddBook(dto, token);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(2, okResult.Value);

            mockService.Verify(v => v.DoesBookAlreadyExsist(dto, token), Times.Once());
            mockService.Verify(v => v.AddBook(dto, token), Times.Once());
        }

        [Fact]
        public async Task AddBookReturnsBadRequestWhenBookIsAlreadyExsist()
        {
            var dto = new AddBookDto
            {
                Title = "Title",
                AuthorId = 1,
                PublishYear = 2001
            };
            var mockService = new Mock<IBooksService>();
            var mockLogger = new Mock<ILogger<BooksController>>();

            var token = new CancellationToken();
            mockService.Setup(s => s.DoesBookAlreadyExsist(dto, token)).ReturnsAsync(true);
            var controller = new BooksController(mockService.Object, mockLogger.Object);
            var result = await controller.AddBook(dto, token);
            var badReqResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Эта книга уже добавлена", badReqResult.Value);

            mockService.Verify(v => v.DoesBookAlreadyExsist(dto, token), Times.Once());
        }
    }
}