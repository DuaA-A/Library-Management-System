using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Data;
using DataAccessLayer.Entitiies;
using DataAccessLayer.Repositories;
using BusinessLayer.Services;

string connectionString =
    "Host=localhost;Port=5432;Database=LibraryManagementDb;Username=postgres;Password=1234";

var options = new DbContextOptionsBuilder<LibraryDbContext>()
    .UseNpgsql(connectionString)
    .Options;

using var dbContext = new LibraryDbContext(options);

if (!dbContext.Database.CanConnect()){
    Console.WriteLine("Could not connect to PostgreSQL.");
    return;
}
//unit of work
var bookRepo = new BookRepository(dbContext);
var memberRepo = new MemberRepository(dbContext);
var loanRepo = new LoanRepository(dbContext);

var bookService = new BookService(bookRepo);
var memberService = new MemberService(memberRepo);
var loanService = new LoanService(loanRepo, bookRepo, memberRepo);

bool running = true;
while (running){
    Console.WriteLine("\n LIBRARY MANAGEMENT");
    Console.WriteLine("1. Add Book");
    Console.WriteLine("2. List All Books");
    Console.WriteLine("3. Search Books");
    Console.WriteLine("4. Register Member");
    Console.WriteLine("5. List Members");
    Console.WriteLine("6. Borrow Book");
    Console.WriteLine("7. Return Book");
    Console.WriteLine("8. Active Loans for Member");
    Console.WriteLine("9. Overdue Loans");
    Console.WriteLine("0. Exit");
    Console.Write("Choice: ");

    string? choice = Console.ReadLine();

    switch (choice){
        case "1":

            Console.Write("ISBN: "); string isbn = Console.ReadLine()!;
            Console.Write("Title: "); string title = Console.ReadLine()!;
            Console.Write("Author: "); string author = Console.ReadLine()!;
            bookService.AddBook(new Book(isbn, title, author));
            Console.WriteLine("Book added.");
            break;

        case "2":
            var books = bookService.GetAllBooks();
            if (books.Count == 0){
                Console.WriteLine("No books found.");
                break;
            }
            foreach (var book in books){
                string availability = book.IsAvailable ? "Available" : "Borrowed";
                Console.WriteLine($"[{availability}] {book.Title} by {book.Author} | ISBN: {book.ISBN}");
            }
            break;

        case "3":
            Console.Write("Search: "); string query = Console.ReadLine()!;
            var searchResults = bookService.SearchBooks(query);
            if (searchResults.Count == 0){
                Console.WriteLine("No books found.");
                break;
            }
            foreach (var book in searchResults)
                Console.WriteLine($"{book.Title} by {book.Author} | ISBN: {book.ISBN} ");
            break;

        case "4":
            Console.Write("Name: "); string name = Console.ReadLine()!;
            Console.Write("Type (1=Regular, 2=Premium): "); string type = Console.ReadLine()!;
            bool isPremiumMember = type == "2";
            Member member = new Member(name, isPremiumMember);//add validation on the length 
            memberService.AddMember(member);
            Console.WriteLine($"Member registered. ID: {member.MemberId}");
            break;

        case "5":

            var members = memberService.GetAllMembers();
            if (members.Count == 0){
                Console.WriteLine("No members found.");
                break;
            }
            foreach (var m in members)
                Console.WriteLine($"[{m.GetType().Name}] {m.Name} | ID: {m.MemberId}");
            break;

        case "6":
            Console.Write("Book ISBN: "); string bIsbn = Console.ReadLine()!;
            Console.Write("Member ID: "); Guid mId = Guid.Parse(Console.ReadLine()!);
            Console.WriteLine(loanService.BorrowBook(bIsbn, mId));
            break;

        case "7":
            Console.Write("Book ISBN: "); string rIsbn = Console.ReadLine()!;
            Console.Write("Member ID: "); Guid rMId = Guid.Parse(Console.ReadLine()!);
            Console.WriteLine(loanService.ReturnBook(rIsbn, rMId));
            break;

        case "8":
            Console.Write("Member ID: "); Guid lMId = Guid.Parse(Console.ReadLine()!);
            var activeLoans = loanService.GetActiveLoans(lMId);
            foreach (var loan in activeLoans)
                Console.WriteLine($"{loan.Book.Title} | Due: {loan.DueDate:dd/MM/yyyy}");
            break;

        case "9":
            var overdueLoans = loanService.GetOverdueLoans();
            foreach (var loan in overdueLoans)
                Console.WriteLine($"{loan.Book.Title} | {loan.Member.Name} | Due: {loan.DueDate:dd/MM/yyyy}");
            break;

        case "0":
            running = false;
            break;

        default:
            Console.WriteLine("Invalid choice.");
            break;
    }
}
