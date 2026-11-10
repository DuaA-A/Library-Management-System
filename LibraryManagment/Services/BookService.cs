using LibraryManagment.Entitiies;
using LibraryManagment.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagment.Services{
    public class BookService{
        private BookRepository _bookRepo;

        public BookService(BookRepository bookRepo){
            _bookRepo = bookRepo;
        }
        public string AddBook(Book book) {

            string isbn = book.ISBN.Trim().ToLower();
            if (book == null)
                return "Book cannot be null.";

            if (string.IsNullOrWhiteSpace(book.ISBN))
                return "Book ISBN cannot be empty.";

            if (!_bookRepo.AddBook(book))
                return $"A book with ISBN '{book.ISBN}' already exists.";

            return $"book {book.Title} added successfully";
        }
        
        
        public List<Book> GetAllBooks(){
            return _bookRepo.GetAllBooks();
        }


        public Book? GetBookById(string isbn){
            if (string.IsNullOrWhiteSpace(isbn))
                return null;
            return _bookRepo.GetBookById(isbn);
        }
        
        
        public List<Book> SearchBooks(string key){
            
            List<Book> results = new List<Book>();
            foreach (Book book in _bookRepo.GetAllBooks())
                if (book.Title.Contains(key) || book.Author.Contains(key))
                    results.Add(book);

            return results;
        }

    }
}
