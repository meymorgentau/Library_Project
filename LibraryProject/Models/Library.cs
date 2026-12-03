
using System.Collections.Generic;
using LibraryProject.Patterns.Observer;

namespace LibraryProject.Models
{
    public class Library : LibrarySubject
    {
        public List<Book> Books { get; set; }
        public List<Reader> Readers { get; set; }
        public List<Librarian> Librarians { get; set; }
        public List<BookLoan> Loans { get; set; }
        public List<HistoryEntry> History { get; set; }
        public List<Notification> Notifications { get; set; }

        public Library()
        {
            Books = new List<Book>();
            Readers = new List<Reader>();
            Librarians = new List<Librarian>();
            Loans = new List<BookLoan>();
            History = new List<HistoryEntry>();
            Notifications = new List<Notification>();

            // Создаём одного библиотекаря по умолчанию
            Librarians.Add(new Librarian(
                1,
                "Библиотекарь",
                "Библиотекарь"
            ));
        }

        // Сообщаем наблюдателям об изменении данных
        public void OnDataChanged()
        {
            Notify();
        }
    }
}
