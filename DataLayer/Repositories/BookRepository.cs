using DataAccessLayer.Data;
using DataAccessLayer.Entitiies;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DataAccessLayer.Repositories
{
    public class BookRepository
    {
        private readonly LibraryDbContext _context;

        public BookRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public bool AddBook(Book book)
        {
            if (book == null) return false;

            if (ExistsByIsbn(book.ISBN))
                return false;

            _context.Books.Add(book);
            _context.SaveChanges();
            return true;
        }

        public List<Book> GetAllBooks()
        {
            return _context.Books
                .AsNoTracking()
                .ToList();
        }

        public Book? GetBookById(Guid bookId)
        {
            return _context.Books.FirstOrDefault(book => book.BookId == bookId);
        }

        public Book? GetBookById(string isbn)
        {
            return GetByIsbn(isbn);
        }

        public Book? GetByIsbn(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                return null;

            string normalizedIsbn = isbn.Trim().ToLower();
            return _context.Books.FirstOrDefault(book => book.ISBN.ToLower() == normalizedIsbn);
        }

        public bool ExistsByIsbn(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                return false;

            string normalizedIsbn = isbn.Trim().ToLower();
            return _context.Books.Any(book => book.ISBN.ToLower() == normalizedIsbn);
        }

        public bool UpdateBook(Book book)
        {
            if (book == null) return false;

            _context.Books.Update(book);
            _context.SaveChanges();
            return true;
        }

        public int SaveChanges()
        {
            return _context.SaveChanges();
        }
    }
}
