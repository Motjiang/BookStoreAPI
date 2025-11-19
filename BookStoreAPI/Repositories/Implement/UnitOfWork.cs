using BookStoreAPI.Data;
using BookStoreAPI.Models;
using BookStoreAPI.Repositories.Interface;

namespace BookStoreAPI.Repositories.Implement
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IRepository<Book> _books;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public IRepository<Book> Books => _books ??= new Repository<Book>(_context);

        public async Task<bool> CompleteAsync() => (await _context.SaveChangesAsync()) > 0;

        public async Task<bool> BookExistsAsync(string title, string author, int? ignoreId = null)
        {
            return await Books.ExistsAsync(b => // <-- use property, not field
                b.Title.ToLower() == title.ToLower() &&
                b.Author.ToLower() == author.ToLower() &&
                (ignoreId == null || b.Id != ignoreId)
            );
        }

        public void Dispose() => _context.Dispose();
    }
}
