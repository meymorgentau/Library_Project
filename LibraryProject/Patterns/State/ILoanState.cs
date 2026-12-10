
using LibraryProject.Models;

namespace LibraryProject.Patterns.State
{
    public interface ILoanState
    {
        string Name { get; }

        void ReturnBook(BookLoan loan);

        void ExtendLoan(BookLoan loan, int extensionDays);
    }
}
