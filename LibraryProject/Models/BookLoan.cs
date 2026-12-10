
using System;
using LibraryProject.Patterns.State;

namespace LibraryProject.Models
{
    public class BookLoan
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int ReaderId { get; set; }
        public int LibrarianId { get; set; }

        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        // Название текущего состояния для сохранения данных
        public string Status { get; private set; }

        // Объект текущего состояния
        private ILoanState currentState;

        public BookLoan()
        {
            ChangeState(new ActiveLoanState());
        }

        public BookLoan(
            int id,
            int bookId,
            int readerId,
            int librarianId,
            DateTime issueDate,
            DateTime dueDate)
        {
            Id = id;
            BookId = bookId;
            ReaderId = readerId;
            LibrarianId = librarianId;
            IssueDate = issueDate;
            DueDate = dueDate;
            ReturnDate = null;

            ChangeState(new ActiveLoanState());
        }

        // Изменение текущего состояния
        private void ChangeState(ILoanState newState)
        {
            currentState = newState;
            Status = newState.Name;
        }

        // Восстановление состояния после загрузки данных
        public void RestoreState(string status)
        {
            switch (status)
            {
                case "Active":
                    ChangeState(new ActiveLoanState());
                    break;

                case "Overdue":
                    ChangeState(new OverdueLoanState());
                    break;

                case "Completed":
                    ChangeState(new CompletedLoanState());
                    break;

                default:
                    throw new ArgumentException(
                        "Неизвестное состояние выдачи.");
            }
        }

        // Возврат книги
        public void ReturnBook()
        {
            currentState.ReturnBook(this);
        }

        // Продление срока выдачи
        public void ExtendLoan(int extensionDays)
        {
            currentState.ExtendLoan(this, extensionDays);
        }

        // Завершение выдачи
        public void Complete()
        {
            if (ReturnDate.HasValue)
            {
                throw new InvalidOperationException(
                    "Эта книга уже возвращена.");
            }

            ReturnDate = DateTime.Now;
            ChangeState(new CompletedLoanState());
        }

        // Изменение даты возврата
        public void SetDueDate(DateTime newDueDate)
        {
            DueDate = newDueDate;
        }

        // Проверка просрочки
        public void CheckOverdue(DateTime today)
        {
            if (currentState is ActiveLoanState &&
                !ReturnDate.HasValue &&
                DueDate.Date < today.Date)
            {
                ChangeState(new OverdueLoanState());
            }
        }
    }
}
