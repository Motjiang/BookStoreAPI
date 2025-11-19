using BookStoreAPI.Models;
using BookStoreAPI.Repositories.Implement;
using BookStoreAPI.Tests.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStoreAPI.Tests.Repositories
{
    public class UnitOfWorkRepositoryTests
    {
        [Fact]
        public async Task BookExistsAsync_ShouldReturnTrue_WhenBookExists()
        {
            var context = TestDbContextFactory.Create();
            var unitOfWork = new UnitOfWork(context);

            var exists = await unitOfWork.BookExistsAsync("Clean Code", "Robert Martin");

            Assert.True(exists);
        }

        [Fact]
        public async Task BookExistsAsync_ShouldReturnFalse_WhenBookDoesNotExist()
        {
            var context = TestDbContextFactory.Create();
            var unitOfWork = new UnitOfWork(context);

            var exists = await unitOfWork.BookExistsAsync("Unknown Book", "Someone");

            Assert.False(exists);
        }

        [Fact]
        public async Task AddBook_ShouldSaveBookSuccessfully()
        {
            var context = TestDbContextFactory.Create();
            var unitOfWork = new UnitOfWork(context);

            var book = new Book { Title = "Refactoring", Author = "Martin Fowler", Price = 450 };
            await unitOfWork.Books.AddAsync(book);
            await unitOfWork.CompleteAsync();

            var exists = await unitOfWork.BookExistsAsync("Refactoring", "Martin Fowler");
            Assert.True(exists);
        }

        [Fact]
        public async Task GetById_ShouldReturnCorrectBook()
        {
            // Arrange
            var context = TestDbContextFactory.Create();
            var unitOfWork = new UnitOfWork(context);

            var existingBook = (await unitOfWork.Books.GetAllAsync()).First();

            // Act
            var book = await unitOfWork.Books.GetByIdAsync(existingBook.Id);

            // Assert
            Assert.NotNull(book);
            Assert.Equal(existingBook.Title, book.Title);
            Assert.Equal(existingBook.Author, book.Author);
        }

        [Fact]
        public async Task GetById_ShouldReturnNull_WhenBookDoesNotExist()
        {
            // Arrange
            var context = TestDbContextFactory.Create();
            var unitOfWork = new UnitOfWork(context);

            // Act
            var book = await unitOfWork.Books.GetByIdAsync(-1); 

            // Assert
            Assert.Null(book);
        }

        [Fact]
        public async Task UpdateBook_ShouldModifyBookSuccessfully()
        {
            // Arrange
            var context = TestDbContextFactory.Create();
            var unitOfWork = new UnitOfWork(context);

            var book = await unitOfWork.Books.GetAllAsync();
            var existingBook = book.First();
            existingBook.Price = 500;

            // Act
            unitOfWork.Books.Update(existingBook);
            await unitOfWork.CompleteAsync();

            // Assert
            var updatedBook = await unitOfWork.Books.GetByIdAsync(existingBook.Id);
            Assert.Equal(500, updatedBook.Price);
        }

        [Fact]
        public async Task DeleteBook_ShouldRemoveBookSuccessfully()
        {
            // Arrange
            var context = TestDbContextFactory.Create();
            var unitOfWork = new UnitOfWork(context);

            var book = (await unitOfWork.Books.GetAllAsync()).First();

            // Act
            unitOfWork.Books.Delete(book);
            await unitOfWork.CompleteAsync();

            // Assert
            var exists = await unitOfWork.BookExistsAsync(book.Title, book.Author);
            Assert.False(exists);
        }
    }
}
