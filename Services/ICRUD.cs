using Assignment11._1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment11._1.Services
{
    public interface ICRUD
    {
        void AddBook(Book book);
        List<Book> GetAllBooks();
        Book GetBookById(string ISBN);
        void UpdateBook(Book book);
        void DeleteBook(Book book);
    }
}
