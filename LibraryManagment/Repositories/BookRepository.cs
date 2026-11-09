using LibraryManagment.Entitiies;
using LibraryManagment.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagment.Repositories{
    public class BookRepository{
        private readonly LibraryDbContext _context;

        public BookRepository(LibraryDbContext context){
            _context = context;
        }

        public bool AddBook(Book book){
            if (book == null)
                return false;

            if (string.IsNullOrWhiteSpace(book.ISBN))
                return false;

            string isbn = book.ISBN.Trim().ToLower();

            if (_context.Books.Any(existingBook =>
                    existingBook.ISBN.ToLower() == isbn))
                return false;

            _context.Books.Add(book);
            _context.SaveChanges();
            return true;
        }

        public List<Book> GetAllBooks(){
            return _context.Books
                .AsNoTracking()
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
