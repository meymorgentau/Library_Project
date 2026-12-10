
using System;
using LibraryProject.Models;

namespace LibraryProject.Patterns.State
{
    public class OverdueLoanState : ILoanState
    {
        public string Name
        {
            get { return "Overdue"; }
        }

        // Возврат просроченной книги разрешён
        public void ReturnBook(BookLoan loan)
        {
            loan.Complete();
        }

        // Продление просроченной выдачи запрещено
        public void ExtendLoan(BookLoan loan, int extensionDays)
        {
            throw new InvalidOperationException(
                "Нельзя продлить срок просроченной выдачи.");
        }
    }
}
