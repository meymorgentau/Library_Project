
using System;
using System.Collections.Generic;
using System.Linq;
using LibraryProject.Models;
using LibraryProject.Services;

namespace LibraryProject.Controllers
{
    public class LoanController
    {
        private readonly Library library;
        private readonly DataStorage storage;

        public LoanController(Library library, DataStorage storage)
        {
            this.library = library;
            this.storage = storage;
        }

        public List<BookLoan> GetAllLoans()
        {
            return library.Loans.ToList();
        }

        public void IssueBook(int bookId, int readerId, int loanDays)
        {
            Book book = library.Books.FirstOrDefault(
                b => b.Id == bookId
            );

            if (book == null)
                throw new InvalidOperationException(
                    "Книга не найдена."
                );

            Reader reader = library.Readers.FirstOrDefault(
                r => r.Id == readerId
            );

            if (reader == null)
                throw new InvalidOperationException(
                    "Читатель не найден."
                );

            if (!book.IsAvailable())
                throw new InvalidOperationException(
                    "Нет доступных экземпляров книги."
                );

            if (loanDays <= 0)
                throw new ArgumentException(
                    "Срок выдачи должен быть больше нуля."
                );

            int newId = library.Loans.Count == 0
                ? 1
                : library.Loans.Max(l => l.Id) + 1;

            DateTime issueDate = DateTime.Now;
            DateTime dueDate = issueDate.AddDays(loanDays);

            BookLoan loan = new BookLoan(
                newId,
                bookId,
                readerId,
                library.Librarians[0].Id,
                issueDate,
                dueDate
            );

            book.DecreaseAvailableCopies();
            library.Loans.Add(loan);

            AddHistory(
                "Выдача",
                "Книга \"" + book.Title +
                "\" выдана читателю " + reader.FullName
            );

            SaveChanges();
        }

        public void ReturnBook(int loanId)
        {
            BookLoan loan = GetActiveLoan(loanId);

            Book book = library.Books.FirstOrDefault(
                b => b.Id == loan.BookId
            );

            if (book == null)
                throw new InvalidOperationException(
                    "Книга не найдена."
                );

            loan.ReturnBook();
            book.IncreaseAvailableCopies();

            Reader reader = library.Readers.FirstOrDefault(
                r => r.Id == loan.ReaderId
            );

            AddHistory(
                "Возврат",
                "Книга \"" + book.Title +
                "\" возвращена читателем " +
                (reader == null ? "неизвестным читателем" : reader.FullName)
            );

            SaveChanges();
        }


        public void ExtendLoan(int loanId, int extensionDays)
        {
            if (extensionDays <= 0)
                throw new ArgumentException(
                    "Количество дней продления должно быть больше нуля.");

            BookLoan loan = GetActiveLoan(loanId);

            loan.ExtendLoan(extensionDays);

            AddHistory(
                "Продление",
                "Срок выдачи книги ID " + loan.BookId +
                " продлён на " + extensionDays +
                " дней, новая дата возврата: " +
                loan.DueDate.ToShortDateString()
            );

            SaveChanges();
        }


        public void CheckOverdueLoans()
        {
            bool changed = false;

            foreach (BookLoan loan in library.Loans)
            {
                string oldStatus = loan.Status;

                loan.CheckOverdue(DateTime.Today);

                if (oldStatus != loan.Status)
                    changed = true;
            }

            if (changed)
                SaveChanges();
        }

        private BookLoan GetActiveLoan(int loanId)
        {
            BookLoan loan = library.Loans.FirstOrDefault(
                l => l.Id == loanId
            );

            if (loan == null)
                throw new InvalidOperationException(
                    "Выдача не найдена."
                );

            if (loan.ReturnDate.HasValue)
                throw new InvalidOperationException(
                    "Книга уже возвращена."
                );

            return loan;
        }

        private void AddHistory(string action, string description)
        {
            int newId = library.History.Count == 0
                ? 1
                : library.History.Max(h => h.Id) + 1;

            library.History.Add(new HistoryEntry(
                newId,
                action,
                description,
                DateTime.Now,
                library.Librarians[0].FullName
            ));
        }

        private void SaveChanges()
        {
            storage.Save(library);
            library.OnDataChanged();
        }
    }
}
