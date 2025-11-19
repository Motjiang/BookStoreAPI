using BookStoreAPI.Models;
using BookStoreAPI.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreAPI.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<BooksController> _logger;

        public BooksController(IUnitOfWork unitOfWork, ILogger<BooksController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetBooks()
        {
            var books = await _unitOfWork.Books.GetAllAsync();
            return Ok(books);
        }

        [HttpGet("get-single/{id}")]
        public async Task<IActionResult> GetBook(int id)
        {
            var book = await _unitOfWork.Books.GetByIdAsync(id);
            if (book == null) return NotFound();
            return Ok(book);
        }

        [HttpPost("add")]
        public async Task<IActionResult> CreateBook(Book book)
        {
            _logger.LogInformation("Attempting to create book {@Book}", book);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state while creating book");
                return BadRequest(ModelState);
            }

            if (await _unitOfWork.BookExistsAsync(book.Title, book.Author))
            {
                _logger.LogWarning("Duplicate book detected: {Title} by {Author}",
                    book.Title, book.Author);

                return Conflict("A book with the same title and author already exists.");
            }

            await _unitOfWork.Books.AddAsync(book);
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Book created successfully: {@Book}", book);

            return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateBook(int id, Book book)
        {
            _logger.LogInformation("Attempting to update book with ID {Id}", id);

            if (id != book.Id)
            {
                _logger.LogWarning("ID mismatch on update. Route ID: {RouteId}, Body ID: {BodyId}", id, book.Id);
                return BadRequest("ID mismatch");
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for book update");
                return BadRequest(ModelState);
            }

            if (await _unitOfWork.BookExistsAsync(book.Title, book.Author, id))
            {
                _logger.LogWarning("Duplicate detected during update. Book: {@Book}", book);
                return Conflict("Another book with the same title and author already exists.");
            }

            _unitOfWork.Books.Update(book);
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Book updated successfully: {@Book}", book);

            return NoContent();
        }

        [HttpDelete("remove/{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            _logger.LogInformation("Attempting to delete book with ID {Id}", id);

            var book = await _unitOfWork.Books.GetByIdAsync(id);
            if (book == null)
            {
                _logger.LogWarning("Delete failed: Book with ID {Id} not found", id);
                return NotFound();
            }

            _unitOfWork.Books.Delete(book);
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Book deleted successfully: {@Book}", book);

            return NoContent();
        }
    }
}
