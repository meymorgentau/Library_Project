
using System;

namespace LibraryProject.Models
{
    public class Notification
    {
        public int Id { get; set; }

        // Заголовок уведомления
        public string Title { get; set; }

        // Основной текст уведомления
        public string Message { get; set; }

        // Дата создания уведомления
        public DateTime Date { get; set; }

        // Прочитано ли уведомление
        public bool IsRead { get; set; }

        public Notification() { }

        public Notification(int id, string title,
                            string message, DateTime date)
        {
            Id = id;
            Title = title;
            Message = message;
            Date = date;
            IsRead = false;
        }
    }
}
