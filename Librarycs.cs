//BorrowBook
public string BorrowBook(string isbn, string memberId)
{
    // 1. find the book — what if null?
    var book = _bookRepo.GetBookByIsbn(isbn);
    if (book == null) return "Book not found.";

    // 2. find the member — what if null?
    var member = ??? // you do this one

    // 3. is book available?
    if (book.Status != BookStatus.Available)
        return "Book is not available.";

    // 4. count member's active loans
    //    get all loans → filter by this memberId → count Active ones
    //    compare against member.MaxBorrowedBooks
    var allLoans = _loanRepo.GetAllLoans();
    int activeCount = 0;
    foreach (var loan in allLoans)
    {
        if (loan.Member.MemberId == memberId && loan.Status == LoanStatus.Active)
            activeCount++;
    }
    if (activeCount >= member.MaxBorrowedBooks)
        return "Member has reached their loan limit.";

    // 5. all checks passed — do the work
    var newLoan = new Loan(book, member, DateTime.Today);
    _loanRepo.AddLoan(newLoan);
    book.Status = BookStatus.Borrowed;  // ← wait, can you do this?
                                        // check your Book class — is Status settable?

    return "Book borrowed successfully.";
}
// Hint: book.Status = BookStatus.Borrowed only works if Status has a public setter { get; set; }. Check your Book class — does it?

//ReturnBook — Your Turn to Think
//Steps:

//1.Find the book by ISBN
//2. Find the active loan for this book
//   → loop through all loans
//   → find where loan.Book.ISBN == isbn AND loan.Status == Active
//3. If no active loan → return error message
//4. Close the loan → but Status and ActualReturnDate are private set...
//   → You need to add a Return() method to your Loan class
//5.Set book status back to Available
Before writing ReturnBook, go to your Loan.cs and add:

csharp
public void Return()
{
    ActualReturnDate = DateTime.Today;
    Status = LoanStatus.Returned;
}

//-------------------------------------

