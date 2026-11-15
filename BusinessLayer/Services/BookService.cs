using DataAccessLayer.Entitiies;
using DataAccessLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLayer.Services
{
    public class BookService
    {
        private readonly BookRepository _bookRepo;

        public BookService(BookRepository bookRepo)
        {
            _bookRepo = bookRepo;
        }

        public (bool Success, string Message, Book? Book) CreateBook(string isbn, string title, string author, int copies)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                return (false, "Book ISBN is required.", null);

            if (string.IsNullOrWhiteSpace(title))
                return (false, "Book title is required.", null);

            if (string.IsNullOrWhiteSpace(author))
                return (false, "Book author is required.", null);

            if (copies <= 0)
                return (false, "Available copies must be a positive integer greater than zero.", null);

            if (_bookRepo.ExistsByIsbn(isbn))
                return (false, $"A book with ISBN '{isbn}' already exists.", null);

            var book = new Book(isbn.Trim(), title.Trim(), author.Trim())
            {
                AvailableCopies = copies
            };

            bool added = _bookRepo.AddBook(book);
            if (!added)
                return (false, "Failed to save the book to the database.", null);

            return (true, $"Book '{book.Title}' added successfully.", book);
        }

        public string AddBook(Book book)
        {
            if (book == null)
                return "Book cannot be null.";

            if (string.IsNullOrWhiteSpace(book.ISBN))
                return "Book ISBN cannot be empty.";

            if (string.IsNullOrWhiteSpace(book.Title))
                return "Book title cannot be empty.";

            if (string.IsNullOrWhiteSpace(book.Author))
                return "Book author cannot be empty.";

            if (book.AvailableCopies <= 0)
                book.AvailableCopies = 1;

            if (_bookRepo.ExistsByIsbn(book.ISBN))
                return $"A book with ISBN '{book.ISBN}' already exists.";

            if (!_bookRepo.AddBook(book))
                return "Could not add the book.";

            return $"book {book.Title} added successfully";
        }

        public List<Book> GetAllBooks()
        {
            return _bookRepo.GetAllBooks();
        }

        public Book? GetBookById(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                return null;

            return _bookRepo.GetBookById(isbn);
        }

        public Book? GetById(Guid bookId)
        {
            if (bookId == Guid.Empty)
                return null;

            return _bookRepo.GetBookById(bookId);
        }

        public List<Book> SearchBooks(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return GetAllBooks();

            string normalized = key.Trim().ToLower();
            return _bookRepo.GetAllBooks()
                .Where(b => (b.Title != null && b.Title.ToLower().Contains(normalized)) ||
                            (b.Author != null && b.Author.ToLower().Contains(normalized)) ||
                            (b.ISBN != null && b.ISBN.ToLower().Contains(normalized)))
                .ToList();
        }
    }
}
