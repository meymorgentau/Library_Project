
using System.Collections.Generic;
using System.Linq;
using LibraryProject.Models;
using LibraryProject.Services;

namespace LibraryProject.Controllers
{
    public class NotificationController
    {
        private readonly Library library;
        private readonly DataStorage storage;

        public NotificationController(Library library, DataStorage storage)
        {
            this.library = library;
            this.storage = storage;
        }

        public List<Notification> GetAllNotifications()
        {
            return library.Notifications
                .OrderByDescending(n => n.Date)
                .ToList();
        }

        public List<Notification> GetUnreadNotifications()
        {
            return library.Notifications
                .Where(n => !n.IsRead)
                .OrderByDescending(n => n.Date)
                .ToList();
        }

        public void MarkAsRead(int id)
        {
            Notification notification =
                library.Notifications.FirstOrDefault(
                    n => n.Id == id
                );

            if (notification == null)
                return;

            notification.IsRead = true;

            SaveChanges();
        }

        public void MarkAllAsRead()
        {
            foreach (Notification notification in library.Notifications)
            {
                notification.IsRead = true;
            }

            SaveChanges();
        }

        private void SaveChanges()
        {
            storage.Save(library);
            library.OnDataChanged();
        }
    }
}
