
using System;
using LibraryProject.Models;

namespace LibraryProject.Patterns.State
{
    public class CompletedLoanState : ILoanState
    {
        public string Name
        {
            get { return "Completed"; }
        }

        // Повторный возврат запрещён
        public void ReturnBook(BookLoan loan)
        {
            throw new InvalidOperationException(
                "Эта книга уже возвращена.");
        }

        // Продление завершённой выдачи запрещено
        public void ExtendLoan(BookLoan loan, int extensionDays)
        {
            throw new InvalidOperationException(
                "Нельзя продлить завершённую выдачу.");
        }
    }
}
