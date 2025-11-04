using Assignment11._1.Data;
using Assignment11._1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assignment11._1.Services;
using Assignment11._1.Data;
using Assignment11._1.Models;

namespace Assignment11._1.Services
{
    public class CRUD : ICRUD
    {
        private BookContext context;
        public CRUD(BookContext _context)
        {
            context = _context;
        }
        public void AddBook(Book book)
        {
            context.Books.Add(book);
            context.SaveChanges();
        }

        public void DeleteBook(Book book)
        {
            context.Books.Remove(book);
            context.SaveChanges();
        }

        public List<Book> GetAllBooks()
        {
            return context.Books.ToList();
        }

        public Book GetBookById(string ISBN)
        {
            return context.Books.Find(ISBN);
        }

        public void UpdateBook(Book book)
        {
            context.Books.Update(book);
            context.SaveChanges();
        }
    }
}
