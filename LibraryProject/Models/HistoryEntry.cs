
using System;

namespace LibraryProject.Models
{
    public class HistoryEntry
    {
        public int Id { get; set; }

        // Описание выполненного действия
        public string Action { get; set; }

        // Дополнительная информация
        public string Description { get; set; }

        // Дата и время действия
        public DateTime Date { get; set; }

        // Кто выполнил действие
        public string LibrarianName { get; set; }

        public HistoryEntry() { }

        public HistoryEntry(int id, string action,
                            string description,
                            DateTime date,
                            string librarianName)
        {
            Id = id;
            Action = action;
            Description = description;
            Date = date;
            LibrarianName = librarianName;
        }
    }
}
