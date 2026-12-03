
using System;
using LibraryProject.Models;

namespace LibraryProject.Patterns.State
{
    public class ActiveLoanState : ILoanState
    {
        public string Name
        {
            get { return "Active"; }
        }

        // Возврат книги
        public void ReturnBook(BookLoan loan)
        {
            loan.Complete();
        }

        // Продление срока выдачи
        public void ExtendLoan(BookLoan loan)
        {
            loan.SetDueDate(loan.DueDate.AddDays(14));
        }
    }
}
