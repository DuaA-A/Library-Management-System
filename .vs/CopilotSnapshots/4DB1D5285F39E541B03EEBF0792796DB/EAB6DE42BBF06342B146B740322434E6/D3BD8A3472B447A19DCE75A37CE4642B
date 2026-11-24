using LibraryManagment.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using LibraryManagment.Entitiies;

namespace LibraryManagment.Services{
    public class BookService{
        private BookRepository _bookRepo;

        public BookService(BookRepository bookRepo){
            _bookRepo = bookRepo;
        }


        public string AddBook(Book book) {  
            //add conditions check
            _bookRepo.AddBook(book);
            return $"book {book.Title} added successfully";
        }
        
        
        public List<Book> GetAllBooks(){
            return _bookRepo.GetAllBooks();
        }


        public Book? GetBookById(string isbn){
            return _bookRepo.GetBookById(isbn);
        }
        
        
        public List<Book> SearchBooks(string query){//query is missleading
            
            List<Book> results = new List<Book>();
            foreach (Book book in _bookRepo.GetAllBooks()){
                if (book.Title.Contains(query) || book.Author.Contains(query))
                    results.Add(book);
            }

            

            return results;
        }

    }
}
