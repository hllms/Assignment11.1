using Assignment11._1.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment11._1.Data
{
    public class BookContext: DbContext
    {
        public DbSet<Book> Books { get; set; }

        public BookContext(DbContextOptions<BookContext> options) : base(options)
        {
            Database.EnsureCreated();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().HasData(GetBooks());
            base.OnModelCreating(modelBuilder);
        }

        private Book[] GetBooks()
        {
            return new Book[]
            {
                new Book
                {
                    ISBN = "978-3-16-148410-0",
                    Title = "The Great Gatsby",
                    Author = "F. Scott Fitzgerald",
                    Description = "A novel set in the Jazz Age that tells the story of Jay Gatsby's unrequited love for Daisy Buchanan.",
                    PublicationYear = 1925,
                    Quantity = 5
                },
                new Book
                {
                    ISBN = "978-0-14-118263-6",
                    Title = "1984",
                    Author = "George Orwell",
                    Description = "A Predictive novel that explores the dangers of totalitarianism and extreme political ideology.",
                    PublicationYear = 1949,
                    Quantity = 8
                }
            };
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
    }
}
