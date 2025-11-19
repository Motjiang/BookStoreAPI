using BookStoreAPI.Models;

namespace BookStoreAPI.Repositories.Interface
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Book> Books { get; }
        Task<bool> CompleteAsync();
        Task<bool> BookExistsAsync(string title, string author, int? ignoreId = null);
    }
}
