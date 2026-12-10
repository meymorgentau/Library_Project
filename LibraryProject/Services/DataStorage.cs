
using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using LibraryProject.Models;

namespace LibraryProject.Services
{
    public class DataStorage
    {
        private readonly string filePath;

        public DataStorage()
        {
            string folderPath = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.ApplicationData),
                "LibraryProject"
            );

            Directory.CreateDirectory(folderPath);

            filePath = Path.Combine(
                folderPath,
                "library.json"
            );
        }

        // Сохранение данных
        public void Save(Library library)
        {
            if (library == null)
                throw new ArgumentNullException("library");

            string json = JsonConvert.SerializeObject(
                library,
                Formatting.Indented
            );

            File.WriteAllText(filePath, json);
        }

        // Загрузка данных
        public Library Load()
        {
            // Если файла ещё нет, создаём библиотеку с начальными данными
            if (!File.Exists(filePath))
            {
                Library newLibrary = CreateInitialLibrary();

                AddDemoLoans(newLibrary);
                AddDemoNotifications(newLibrary);

                Save(newLibrary);

                return newLibrary;
            }

            string json = File.ReadAllText(filePath);

            JsonSerializerSettings settings =
                new JsonSerializerSettings
                {
                    ObjectCreationHandling =
                        ObjectCreationHandling.Replace
                };

            Library library =
                JsonConvert.DeserializeObject<Library>(
                    json,
                    settings
                );

            if (library == null)
                library = CreateInitialLibrary();

            // Проверяем, что коллекции не равны null
            if (library.Books == null)
                library.Books = new System.Collections.Generic.List<Book>();

            if (library.Readers == null)
                library.Readers = new System.Collections.Generic.List<Reader>();

            if (library.Librarians == null)
                library.Librarians = new System.Collections.Generic.List<Librarian>();

            if (library.Loans == null)
                library.Loans = new System.Collections.Generic.List<BookLoan>();

            if (library.History == null)
                library.History = new System.Collections.Generic.List<HistoryEntry>();

            if (library.Notifications == null)
                library.Notifications = new System.Collections.Generic.List<Notification>();

            bool dataChanged = AddDemoLoans(library);

            dataChanged |= AddDemoNotifications(library);

            // Восстанавливаем состояния выдач
            foreach (BookLoan loan in library.Loans)
            {
                if (string.IsNullOrEmpty(loan.Status))
                    loan.RestoreState("Active");
                else
                    loan.RestoreState(loan.Status);

                loan.CheckOverdue(DateTime.Today);
            }

            if (dataChanged)
                Save(library);

            return library;
        }

        // Создание начальных данных библиотеки
        private Library CreateInitialLibrary()
        {
            Library library = new Library();

            // Книги
            library.Books.Add(new Book(
                1, "Мастер и Маргарита",
                "Михаил Булгаков", "Роман", 1967, 5
            ));

            library.Books.Add(new Book(
                2, "Преступление и наказание",
                "Фёдор Достоевский", "Классика", 1866, 4
            ));

            library.Books.Add(new Book(
                3, "Гарри Поттер и философский камень",
                "Джоан Роулинг", "Фэнтези", 1997, 7
            ));

            library.Books.Add(new Book(
                4, "Маленький принц",
                "Антуан де Сент-Экзюпери", "Сказка", 1943, 3
            ));

            library.Books.Add(new Book(
                5, "1984",
                "Джордж Оруэлл", "Антиутопия", 1949, 6
            ));

            library.Books.Add(new Book(
                6, "Властелин колец",
                "Джон Толкин", "Фэнтези", 1954, 4
            ));

            // Читатели
            library.Readers.Add(new Reader(
                1, "Анна Смирнова",
                "ЧБ-001", "+375291112233", "anna@mail.ru"
            ));

            library.Readers.Add(new Reader(
                2, "Иван Петров",
                "ЧБ-002", "+375292223344", "ivan@mail.ru"
            ));

            library.Readers.Add(new Reader(
                3, "Мария Ковалёва",
                "ЧБ-003", "+375293334455", "maria@mail.ru"
            ));

            library.Readers.Add(new Reader(
                4, "Александр Иванов",
                "ЧБ-004", "+375294445566", "alex@mail.ru"
            ));

            return library;
        }

        // Создание демонстрационных выдач
        private bool AddDemoLoans(Library library)
        {
            bool changed = false;

            // Активная выдача
            if (!library.Loans.Any(l => l.Id == 1001))
            {
                BookLoan loan = new BookLoan(
                    1001,
                    1,
                    1,
                    1,
                    DateTime.Today.AddDays(-3),
                    DateTime.Today.AddDays(11)
                );

                library.Loans.Add(loan);

                Book book = library.Books.FirstOrDefault(b => b.Id == 1);

                if (book != null && book.AvailableCopies > 0)
                    book.DecreaseAvailableCopies();

                changed = true;
            }

            // Просроченная выдача
            if (!library.Loans.Any(l => l.Id == 1002))
            {
                BookLoan loan = new BookLoan(
                    1002,
                    2,
                    2,
                    1,
                    DateTime.Today.AddDays(-25),
                    DateTime.Today.AddDays(-11)
                );

                loan.RestoreState("Overdue");

                library.Loans.Add(loan);

                Book book = library.Books.FirstOrDefault(b => b.Id == 2);

                if (book != null && book.AvailableCopies > 0)
                    book.DecreaseAvailableCopies();

                changed = true;
            }

            // Завершённая выдача
            if (!library.Loans.Any(l => l.Id == 1003))
            {
                BookLoan loan = new BookLoan(
                    1003,
                    3,
                    3,
                    1,
                    DateTime.Today.AddDays(-30),
                    DateTime.Today.AddDays(-16)
                );

                loan.ReturnDate = DateTime.Today.AddDays(-15);
                loan.RestoreState("Completed");

                library.Loans.Add(loan);

                changed = true;
            }

            return changed;
        }

        // Создание демонстрационных уведомлений
        private bool AddDemoNotifications(Library library)
        {
            bool changed = false;

            // Просроченный возврат
            if (!library.Notifications.Any(n => n.Id == 2001))
            {
                library.Notifications.Add(new Notification(
                    2001,
                    "Просрочен возврат книги",
                    "Иван Петров не вернул книгу \"Преступление и наказание\" в установленный срок.",
                    DateTime.Today.AddDays(-1)
                ));

                changed = true;
            }

            // Прочитанное уведомление о приближающемся сроке
            if (!library.Notifications.Any(n => n.Id == 2002))
            {
                Notification notification = new Notification(
                    2002,
                    "Скоро срок возврата",
                    "Анна Смирнова должна вернуть книгу \"Мастер и Маргарита\" в ближайшее время.",
                    DateTime.Today
                );

                notification.IsRead = true;
                library.Notifications.Add(notification);

                changed = true;
            }

            // Ещё один просроченный возврат
            if (!library.Notifications.Any(n => n.Id == 2003))
            {
                library.Notifications.Add(new Notification(
                    2003,
                    "Просрочен возврат книги",
                    "Мария Ковалёва не вернула книгу \"Гарри Поттер и философский камень\".",
                    DateTime.Today
                ));

                changed = true;
            }

            // Уведомление о возврате
            if (!library.Notifications.Any(n => n.Id == 2004))
            {
                Notification notification = new Notification(
                    2004,
                    "Книга возвращена",
                    "Иван Петров вернул книгу \"Мастер и Маргарита\".",
                    DateTime.Today.AddDays(-2)
                );

                notification.IsRead = true;
                library.Notifications.Add(notification);

                changed = true;
            }

            // Уведомление о добавлении книги
            if (!library.Notifications.Any(n => n.Id == 2005))
            {
                Notification notification = new Notification(
                    2005,
                    "Новая книга в каталоге",
                    "В библиотечный каталог добавлена книга \"Властелин колец\".",
                    DateTime.Today.AddDays(-3)
                );

                notification.IsRead = true;
                library.Notifications.Add(notification);

                changed = true;
            }

            return changed;
        }
    }
}
