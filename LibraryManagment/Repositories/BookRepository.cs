using System;
using System.Collections.Generic;
using System.Text;
using LibraryManagment.Entitiies;

namespace LibraryManagment.Repositories{
    public class BookRepository{
        private List<Book> Books = new List<Book>();

        public void AddBook(Book book){
            Books.Add(book);
        }

        public List<Book> GetAllBooks(){
            return Books;
        }
        public Book? GetBookById(string isbn){ 
            return Books.Find(b => b.ISBN == isbn);
        }


    }
}
