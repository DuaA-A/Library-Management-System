// Legacy console app - superseded by BookRentalSystem.Api (REST API layer)
// Kept in solution for reference only. The API project is the active entry point.
Console.WriteLine("This console app has been superseded by BookRentalSystem.Api. Please run the API project instead.");

//using System;
//using System.Linq;
//using Microsoft.EntityFrameworkCore;
//using DataAccessLayer.Data;
//using DataAccessLayer.Entitiies;
//using DataAccessLayer.Repositories;
//using BusinessLayer.Services;

//string connectionString =
//    Environment.GetEnvironmentVariable("DB_CONNECTION") ??
//    "Host=localhost;Port=5432;Database=LibraryManagementDb;Username=postgres;Password=1234";

//var options = new DbContextOptionsBuilder<LibraryDbContext>()
//    .UseNpgsql(connectionString)
//    .Options;

//using var dbContext = new LibraryDbContext(options);

//try{
//    if (!dbContext.Database.CanConnect()){
//        Console.WriteLine("Could not connect to PostgreSQL. Please check your database server.");
//        return;
//    }
//}
//catch (Exception ex){
//    Console.WriteLine($"Database connection check skipped/failed: {ex.Message}");
//}

//var bookRepo = new BookRepository(dbContext);
//var memberRepo = new MemberRepository(dbContext);
//var loanRepo = new LoanRepository(dbContext);
//var rentalRepo = new RentalRequestRepository(dbContext);

//var bookService = new BookService(bookRepo);
//var memberService = new MemberService(memberRepo);
//var loanService = new LoanService(loanRepo, bookRepo, memberRepo);
//var rentalService = new RentalRequestService(rentalRepo, bookRepo, memberRepo, loanRepo);

//bool running = true;
//while (running)
//{
//    Console.WriteLine("Library Management system");
//    Console.WriteLine("1.  Add Book");
//    Console.WriteLine("2.  List All Books");
//    Console.WriteLine("3.  Search Books");
//    Console.WriteLine("4.  Register Member");
//    Console.WriteLine("5.  List Members");
//    Console.WriteLine("6.  Borrow Book");
//    Console.WriteLine("7.  Return Book");
//    Console.WriteLine("8.  Active Loans for Member");
//    Console.WriteLine("9.  Overdue Loans");
//    Console.WriteLine("10. Request Rental");
//    Console.WriteLine("11. Review Pending Requests (Admin)");
//    Console.WriteLine("12. View My Rental Requests");
//    Console.WriteLine("0.  Exit");
//    Console.Write("Choice: ");

//    string? choice = Console.ReadLine()?.Trim();

//    switch (choice)
//    {
//        case "1":
//            Console.Write("ISBN: "); string isbn = Console.ReadLine()?.Trim() ?? string.Empty;
//            Console.Write("Title: "); string title = Console.ReadLine()?.Trim() ?? string.Empty;
//            Console.Write("Author: "); string author = Console.ReadLine()?.Trim() ?? string.Empty;
//            Console.Write("Available Copies (default 1): ");
//            string copiesInput = Console.ReadLine()?.Trim() ?? "1";
//            if (!int.TryParse(copiesInput, out int copies) || copies <= 0) copies = 1;

//            var createResult = bookService.CreateBook(isbn, title, author, copies);
//            Console.WriteLine(createResult.Message);
//            break;

//        case "2":
//            var books = bookService.GetAllBooks();
//            if (books.Count == 0)
//            {
//                Console.WriteLine("No books found.");
//                break;
//            }
//            foreach (var book in books)
//            {
//                string availability = book.AvailableCopies > 0 ? $"Available ({book.AvailableCopies} copies)" : "Out of stock";
//                Console.WriteLine($"[{availability}] {book.Title} by {book.Author} | ISBN: {book.ISBN} | ID: {book.BookId}");
//            }
//            break;

//        case "3":
//            Console.Write("Search (Title, Author, or ISBN): "); string query = Console.ReadLine()?.Trim() ?? string.Empty;
//            var searchResults = bookService.SearchBooks(query);
//            if (searchResults.Count == 0)
//            {
//                Console.WriteLine("No books found.");
//                break;
//            }
//            foreach (var book in searchResults)
//            {
//                string availability = book.AvailableCopies > 0 ? $"{book.AvailableCopies} copies available" : "Out of stock";
//                Console.WriteLine($"[{availability}] {book.Title} by {book.Author} | ISBN: {book.ISBN}");
//            }
//            break;

//        case "4":
//            Console.Write("Full Name: "); string fullName = Console.ReadLine()?.Trim() ?? string.Empty;
//            Console.Write("Email: "); string email = Console.ReadLine()?.Trim() ?? string.Empty;
//            Console.Write("Type (1=Regular [max 3], 2=Premium [max 5]): "); string type = Console.ReadLine()?.Trim() ?? "1";
//            bool isPremium = type == "2";

//            if (string.IsNullOrWhiteSpace(fullName))
//            {
//                Console.WriteLine("Name cannot be empty.");
//                break;
//            }

//            if (string.IsNullOrWhiteSpace(email))
//            {
//                email = $"{fullName.Replace(" ", "").ToLower()}@example.com";
//            }

//            var appUser = new ApplicationUser
//            {
//                Id = Guid.NewGuid(),
//                FullName = fullName,
//                UserName = email,
//                Email = email
//            };

//            dbContext.Users.Add(appUser);
//            dbContext.SaveChanges();

//            var member = new Member(isPremium)
//            {
//                UserId = appUser.Id,
//                MaxBorrowedBooks = isPremium ? 5 : 3
//            };

//            memberService.AddMember(member);
//            Console.WriteLine($"Member registered successfully. Member ID: {member.MemberId} | User: {appUser.FullName}");
//            break;

//        case "5":
//            var members = memberService.GetAllMembers();
//            if (members.Count == 0)
//            {
//                Console.WriteLine("No members found.");
//                break;
//            }
//            foreach (var m in members)
//            {
//                string membershipType = m.IsPremiumMember ? "Premium" : "Regular";
//                string displayName = m.User?.FullName ?? "Unknown User";
//                Console.WriteLine($"[{membershipType}] {displayName} | Max Borrow: {m.MaxBorrowedBooks} | ID: {m.MemberId}");
//            }
//            break;

//        case "6":
//            Console.Write("Book ISBN: "); string bIsbn = Console.ReadLine()?.Trim() ?? string.Empty;
//            Console.Write("Member ID: ");
//            if (Guid.TryParse(Console.ReadLine()?.Trim(), out Guid mId))
//            {
//                Console.WriteLine(loanService.BorrowBook(bIsbn, mId));
//            }
//            else
//            {
//                Console.WriteLine("Invalid Member ID format.");
//            }
//            break;

//        case "7":
//            Console.Write("Book ISBN: "); string rIsbn = Console.ReadLine()?.Trim() ?? string.Empty;
//            Console.Write("Member ID: ");
//            if (Guid.TryParse(Console.ReadLine()?.Trim(), out Guid rMId))
//            {
//                Console.WriteLine(loanService.ReturnBook(rIsbn, rMId));
//            }
//            else
//            {
//                Console.WriteLine("Invalid Member ID format.");
//            }
//            break;

//        case "8":
//            Console.Write("Member ID: ");
//            if (Guid.TryParse(Console.ReadLine()?.Trim(), out Guid lMId))
//            {
//                var activeLoans = loanService.GetActiveLoans(lMId);
//                if (activeLoans.Count == 0)
//                {
//                    Console.WriteLine("No active loans for this member.");
//                }
//                else
//                {
//                    foreach (var loan in activeLoans)
//                    {
//                        Console.WriteLine($"{loan.Book?.Title ?? "Book"} | Due: {loan.DueDate:yyyy-MM-dd}");
//                    }
//                }
//            }
//            else
//            {
//                Console.WriteLine("Invalid Member ID format.");
//            }
//            break;

//        case "9":
//            var overdueLoans = loanService.GetOverdueLoans();
//            if (overdueLoans.Count == 0)
//            {
//                Console.WriteLine("No overdue loans.");
//            }
//            else
//            {
//                foreach (var loan in overdueLoans)
//                {
//                    string mName = loan.Member?.User?.FullName ?? "Member";
//                    Console.WriteLine($"{loan.Book?.Title ?? "Book"} | {mName} | Due: {loan.DueDate:yyyy-MM-dd}");
//                }
//            }
//            break;

//        case "10":
//            Console.Write("Member ID: ");
//            if (!Guid.TryParse(Console.ReadLine()?.Trim(), out Guid reqMemberId))
//            {
//                Console.WriteLine("Invalid Member ID format.");
//                break;
//            }
//            Console.Write("Book ID (Guid) or ISBN: ");
//            string bookInput = Console.ReadLine()?.Trim() ?? string.Empty;
//            Book? targetBook = null;
//            if (Guid.TryParse(bookInput, out Guid bGuid))
//            {
//                targetBook = bookService.GetById(bGuid);
//            }
//            else
//            {
//                targetBook = bookService.GetBookById(bookInput);
//            }

//            if (targetBook == null)
//            {
//                Console.WriteLine("Book not found.");
//                break;
//            }

//            var requestResult = rentalService.RequestRental(reqMemberId, targetBook.BookId);
//            Console.WriteLine(requestResult.Message);
//            break;

//        case "11":
//            var pendingList = rentalService.GetPendingRequests();
//            if (pendingList.Count == 0)
//            {
//                Console.WriteLine("No pending rental requests.");
//                break;
//            }
//            Console.WriteLine("\n--- Pending Rental Requests ---");
//            for (int i = 0; i < pendingList.Count; i++)
//            {
//                var req = pendingList[i];
//                Console.WriteLine($"[{i + 1}] ID: {req.RentalRequestId} | Book: {req.BookTitle} | Member: {req.MemberName} | Date: {req.RequestDate:yyyy-MM-dd}");
//            }
//            Console.Write("Enter Request ID to action (or press Enter to skip): ");
//            string actionId = Console.ReadLine()?.Trim() ?? string.Empty;
//            if (Guid.TryParse(actionId, out Guid chosenId))
//            {
//                Console.Write("Action (1=Approve, 2=Reject): ");
//                string actChoice = Console.ReadLine()?.Trim() ?? "1";
//                if (actChoice == "1")
//                {
//                    var appRes = rentalService.ApproveRentalRequest(chosenId);
//                    Console.WriteLine(appRes.Message);
//                }
//                else
//                {
//                    var rejRes = rentalService.RejectRentalRequest(chosenId);
//                    Console.WriteLine(rejRes.Message);
//                }
//            }
//            break;

//        case "12":
//            Console.Write("Member ID: ");
//            if (Guid.TryParse(Console.ReadLine()?.Trim(), out Guid myMemId))
//            {
//                var myRequests = rentalService.GetUserRentalRequests(myMemId);
//                if (myRequests.Count == 0)
//                {
//                    Console.WriteLine("No rental requests found for this member.");
//                }
//                else
//                {
//                    foreach (var req in myRequests)
//                    {
//                        Console.WriteLine($"[{req.StatusName}] Book: {req.BookTitle} | Requested: {req.RequestDate:yyyy-MM-dd} | Reviewed: {req.ReviewedAt:yyyy-MM-dd}");
//                    }
//                }
//            }
//            else
//            {
//                Console.WriteLine("Invalid Member ID format.");
//            }
//            break;

//        case "0":
//            running = false;
//            break;

//        default:
//            Console.WriteLine("Invalid choice.");
//            break;
//    }
//}
