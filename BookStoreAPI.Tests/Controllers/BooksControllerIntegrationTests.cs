using BookStoreAPI.Controllers;
using BookStoreAPI.Models;
using BookStoreAPI.Repositories.Implement;
using BookStoreAPI.Tests.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStoreAPI.Tests.Controllers
{
    public class BooksControllerIntegrationTests
    {
        private BooksController GetControllerWithInMemoryDb()
        {
            var context = TestDbContextFactory.Create();
            var unitOfWork = new UnitOfWork(context);
            var logger = new LoggerFactory().CreateLogger<BooksController>();

            return new BooksController(unitOfWork, logger);
        }

        [Fact]
        public async Task GetBooks_ShouldReturnAllBooks()
        {
            var controller = GetControllerWithInMemoryDb();

            var result = await controller.GetBooks();
            var okResult = Assert.IsType<OkObjectResult>(result);
            var books = Assert.IsAssignableFrom<IEnumerable<Book>>(okResult.Value);

            Assert.Equal(2, books.Count()); // From seeded data
        }

        [Fact]
        public async Task CreateBook_ShouldReturnConflict_WhenDuplicate()
        {
            var controller = GetControllerWithInMemoryDb();

            var book = new Book { Title = "Clean Code", Author = "Robert Martin", Price = 350 };
            var result = await controller.CreateBook(book);

            var conflictResult = Assert.IsType<ConflictObjectResult>(result);
            Assert.Equal("A book with the same title and author already exists.", conflictResult.Value);
        }

        [Fact]
        public async Task CreateBook_ShouldAddBookSuccessfully()
        {
            var controller = GetControllerWithInMemoryDb();

            var book = new Book { Title = "Refactoring", Author = "Martin Fowler", Price = 450 };
            var result = await controller.CreateBook(book);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            var createdBook = Assert.IsType<Book>(createdResult.Value);

            Assert.Equal("Refactoring", createdBook.Title);
            Assert.Equal("Martin Fowler", createdBook.Author);
        }

        [Fact]
        public async Task GetBook_ShouldReturnBook_WhenIdExists()
        {
            // Arrange
            var controller = GetControllerWithInMemoryDb();
            var existingBook = ((await controller.GetBooks()) as OkObjectResult).Value as IEnumerable<Book>;
            var bookId = existingBook.First().Id;

            // Act
            var result = await controller.GetBook(bookId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var book = Assert.IsType<Book>(okResult.Value);
            Assert.Equal(bookId, book.Id);
        }

        [Fact]
        public async Task GetBook_ShouldReturnNotFound_WhenIdDoesNotExist()
        {
            // Arrange
            var controller = GetControllerWithInMemoryDb();
            int nonExistingId = -1;

            // Act
            var result = await controller.GetBook(nonExistingId);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task UpdateBook_ShouldReturnNoContent_WhenSuccessful()
        {
            // Arrange
            var controller = GetControllerWithInMemoryDb();
            var book = ((await controller.GetBooks()) as OkObjectResult).Value as IEnumerable<Book>;
            var bookToUpdate = book.First();
            bookToUpdate.Price = 500;

            // Act
            var result = await controller.UpdateBook(bookToUpdate.Id, bookToUpdate);

            // Assert
            Assert.IsType<NoContentResult>(result);

            // Await the controller action first
            var actionResult = await controller.GetBooks();

            // Cast to OkObjectResult
            var okResult = Assert.IsType<OkObjectResult>(actionResult);

            // Extract the books list
            var books = Assert.IsAssignableFrom<IEnumerable<Book>>(okResult.Value);

            // Use FirstOrDefault() (synchronous) since it's an in-memory list
            var updatedBook = books.FirstOrDefault(b => b.Id == bookToUpdate.Id);

            // Assert
            Assert.NotNull(updatedBook);
            Assert.Equal(500, updatedBook.Price);

        }

        [Fact]
        public async Task DeleteBook_ShouldReturnNoContent_WhenSuccessful()
        {
            // Arrange
            var controller = GetControllerWithInMemoryDb();
            var book = ((await controller.GetBooks()) as OkObjectResult).Value as IEnumerable<Book>;
            var bookToDelete = book.First();

            // Act
            var result = await controller.DeleteBook(bookToDelete.Id);

            // Assert
            Assert.IsType<NoContentResult>(result);

            // Verify deletion
            var booksAfterDelete = ((await controller.GetBooks()) as OkObjectResult).Value as IEnumerable<Book>;
            Assert.DoesNotContain(booksAfterDelete, b => b.Id == bookToDelete.Id);
        }
    }
}
