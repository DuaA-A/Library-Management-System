using DataAccessLayer.Entitiies;
using DataAccessLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using BusinessLayer.DTOs.Requests;
using BusinessLayer.DTOs.Responses;

namespace BusinessLayer.Services{
    public class BookService{
        private readonly BookRepository _bookRepo;

        public BookService(BookRepository bookRepo) {
            _bookRepo = bookRepo;
        }

        public (bool Success, string Message, Book? Book) CreateBook(string isbn, string title, string author, int copies) {
            if (string.IsNullOrWhiteSpace(isbn))
                return (false, "book ISBN is required.", null);

            if (string.IsNullOrWhiteSpace(title))
                return (false, "book title is required.", null);

            if (string.IsNullOrWhiteSpace(author))
                return (false, "book author is required.", null);

            if (copies <= 0)
                return (false, "available copies must be a positive integer greater than zero.", null);

            if (_bookRepo.ExistsByIsbn(isbn))
                return (false, $"book with ISBN '{isbn}' already exists.", null);

            var book = new Book {
                BookId = Guid.NewGuid(),
                ISBN = isbn.Trim(),
                Title = title.Trim(),
                Author = author.Trim(),
                AvailableCopies = copies
            };

            bool added = _bookRepo.AddBook(book);
            if (!added)
                return (false, "failed to save the book to the database.", null);

            return (true, $"book '{book.Title}' added successfully.", book);
        }

        public string AddBook(Book book) {
            if (book == null)
                return "book cannot be null";

            if (string.IsNullOrWhiteSpace(book.ISBN))
                return "book ISBN cannot be empty";

            if (string.IsNullOrWhiteSpace(book.Title))
                return "book title cannot be empty";

            if (string.IsNullOrWhiteSpace(book.Author))
                return "book author cannot be empty";

            if (book.AvailableCopies <= 0)
                book.AvailableCopies = 1;

            if (_bookRepo.ExistsByIsbn(book.ISBN))
                return $"book with ISBN '{book.ISBN}' already exists";

            if (!_bookRepo.AddBook(book))
                return "could not add the book";

            return $"book {book.Title} added successfully";
        }

        public List<Book> GetAllBooks() {
            return _bookRepo.GetAllBooks();
        }

        public Book? GetBookById(string isbn) {
            if (string.IsNullOrWhiteSpace(isbn))
                return null;

            return _bookRepo.GetBookById(isbn);
        }

        public Book? GetById(Guid bookId){
            if (bookId == Guid.Empty)
                return null;

            return _bookRepo.GetBookById(bookId);
        }

        public List<Book> SearchBooks(string key){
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
