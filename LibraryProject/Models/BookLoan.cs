
using System;

namespace LibraryProject.Models
{
    public class BookLoan
    {
        public int Id { get; set; }

        // Какая книга выдана
        public int BookId { get; set; }

        // Кому выдана книга
        public int ReaderId { get; set; }

        // Кто оформил выдачу
        public int LibrarianId { get; set; }

        // Даты выдачи и возврата
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        // Текущее состояние выдачи
        public string Status { get; set; }

        public BookLoan() { }

        public BookLoan(int id, int bookId, int readerId,
                        int librarianId, DateTime issueDate,
                        DateTime dueDate)
        {
            Id = id;
            BookId = bookId;
            ReaderId = readerId;
            LibrarianId = librarianId;
            IssueDate = issueDate;
            DueDate = dueDate;
            ReturnDate = null;
            Status = "Active";
        }
    }
}
