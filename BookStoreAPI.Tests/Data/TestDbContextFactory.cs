using BookStoreAPI.Data;
using BookStoreAPI.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStoreAPI.Tests.Data
{
    public static class TestDbContextFactory
    {
        public static AppDbContext Create()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var context = new AppDbContext(options);

            // Seed initial data
            context.Books.Add(new Book { Title = "Clean Code", Author = "Robert Martin", Price = 350 });
            context.Books.Add(new Book { Title = "The Pragmatic Programmer", Author = "Andrew Hunt", Price = 400 });
            context.SaveChanges();

            return context;
        }
    }
}
