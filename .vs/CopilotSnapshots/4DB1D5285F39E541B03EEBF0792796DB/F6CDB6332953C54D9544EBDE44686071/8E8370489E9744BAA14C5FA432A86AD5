using System;
using System.Collections.Generic;
using System.Text;
using LibraryManagment.Entitiies;

namespace LibraryManagment.Repositories{
    public class LoanRepository{
        private List<Loan> Loans = new List<Loan>();

        public void AddLoan(Loan loan){
            Loans.Add(loan);
        }

        public List<Loan> GetAllLoans(){
            return Loans;
        }
        public Loan? GetLoanById(Guid loanId){
            return Loans.Find(l => l.LoanId == loanId);
        }
    }
}
