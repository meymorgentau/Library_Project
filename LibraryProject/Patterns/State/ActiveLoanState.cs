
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
        public void ExtendLoan(BookLoan loan, int extensionDays)
        {
            if (extensionDays <= 0)
                throw new ArgumentException(
                    "Количество дней продления должно быть больше нуля.");

            loan.SetDueDate(
                loan.DueDate.AddDays(extensionDays)
            );
        }
    }
}
