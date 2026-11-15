using DataAccessLayer.Entitiies;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories{
    public class BookRepository{
        private readonly LibraryDbContext _context;

        public BookRepository(LibraryDbContext context){
            _context = context;
        }

        public bool AddBook(Book book){
            _context.Books.Add(book);
            _context.SaveChanges();
            return true;
        }

        public List<Book> GetAllBooks(){
            return _context.Books
                .AsNoTracking()//why not used when changing 
                .ToList();
        }

        public Book? GetBookById(string isbn){ 
            if (string.IsNullOrWhiteSpace(isbn))
                return null;

            string normalizedIsbn = isbn.Trim().ToLower();

            return _context.Books.FirstOrDefault(book =>
                book.ISBN.ToLower() == normalizedIsbn);
        }


    }
}
