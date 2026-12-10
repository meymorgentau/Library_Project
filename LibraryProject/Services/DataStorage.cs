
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

        // Сохранение данных библиотеки
        public void Save(Library library)
        {
            if (library == null)
                throw new ArgumentNullException("library");

            string json = JsonConvert.SerializeObject(
                library,
                Newtonsoft.Json.Formatting.Indented
            );

            File.WriteAllText(filePath, json);
        }

        // Загрузка данных библиотеки
        public Library Load()
        {
            // Если файл отсутствует, создаём начальные данные
            if (!File.Exists(filePath))
            {
                Library newLibrary = new Library();

                // Добавление книг
                newLibrary.Books.Add(new Book(
                    1,
                    "Мастер и Маргарита",
                    "Михаил Булгаков",
                    "Роман",
                    1967,
                    5
                ));

                newLibrary.Books.Add(new Book(
                    2,
                    "Преступление и наказание",
                    "Фёдор Достоевский",
                    "Классика",
                    1866,
                    4
                ));

                newLibrary.Books.Add(new Book(
                    3,
                    "Гарри Поттер и философский камень",
                    "Джоан Роулинг",
                    "Фэнтези",
                    1997,
                    7
                ));

                newLibrary.Books.Add(new Book(
                    4,
                    "Маленький принц",
                    "Антуан де Сент-Экзюпери",
                    "Сказка",
                    1943,
                    3
                ));

                newLibrary.Books.Add(new Book(
                    5,
                    "1984",
                    "Джордж Оруэлл",
                    "Антиутопия",
                    1949,
                    6
                ));

                newLibrary.Books.Add(new Book(
                    6,
                    "Властелин колец",
                    "Джон Толкин",
                    "Фэнтези",
                    1954,
                    4
                ));

                // Добавление читателей
                newLibrary.Readers.Add(new Reader(
                    1,
                    "Анна Смирнова",
                    "ЧБ-001",
                    "+375291112233",
                    "anna@mail.ru"
                ));

                newLibrary.Readers.Add(new Reader(
                    2,
                    "Иван Петров",
                    "ЧБ-002",
                    "+375292223344",
                    "ivan@mail.ru"
                ));

                newLibrary.Readers.Add(new Reader(
                    3,
                    "Мария Ковалёва",
                    "ЧБ-003",
                    "+375293334455",
                    "maria@mail.ru"
                ));

                newLibrary.Readers.Add(new Reader(
                    4,
                    "Александр Иванов",
                    "ЧБ-004",
                    "+375294445566",
                    "alex@mail.ru"
                ));

                // Добавляем демонстрационные выдачи
                AddDemoLoans(newLibrary);

                // Сохраняем созданные данные
                Save(newLibrary);

                return newLibrary;
            }

            // Читаем сохранённый JSON-файл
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
                return new Library();

            // Проверяем наличие списков
            if (library.Books == null)
                library.Books = new System.Collections.Generic.List<Book>();

            if (library.Readers == null)
                library.Readers = new System.Collections.Generic.List<Reader>();

            if (library.Loans == null)
                library.Loans = new System.Collections.Generic.List<BookLoan>();

            // Добавляем демонстрационные выдачи,
            // если их ещё нет
            bool dataChanged = AddDemoLoans(library);

            // Восстанавливаем состояния выдач
            foreach (BookLoan loan in library.Loans)
            {
                string oldStatus = loan.Status;

                if (string.IsNullOrEmpty(loan.Status))
                    loan.RestoreState("Active");
                else
                    loan.RestoreState(loan.Status);

                loan.CheckOverdue(DateTime.Today);

                if (oldStatus != loan.Status)
                    dataChanged = true;
            }

            // Сохраняем изменения
            if (dataChanged)
                Save(library);

            return library;
        }

        // Создание демонстрационных выдач
        private bool AddDemoLoans(Library library)
        {
            if (library.Books.Count < 3 ||
                library.Readers.Count < 3 ||
                library.Librarians.Count == 0)
                return false;

            bool changed = false;

            int librarianId = library.Librarians[0].Id;

            // 1. Активная выдача
            if (!library.Loans.Any(l => l.Id == 1001))
            {
                Book book = library.Books.FirstOrDefault(
                    b => b.Id == 1);

                if (book != null && book.IsAvailable())
                {
                    DateTime issueDate = DateTime.Today.AddDays(-3);

                    BookLoan loan = new BookLoan(
                        1001,
                        book.Id,
                        1,
                        librarianId,
                        issueDate,
                        DateTime.Today.AddDays(11)
                    );

                    book.DecreaseAvailableCopies();
                    library.Loans.Add(loan);

                    changed = true;
                }
            }

            // 2. Просроченная выдача
            if (!library.Loans.Any(l => l.Id == 1002))
            {
                Book book = library.Books.FirstOrDefault(
                    b => b.Id == 2);

                if (book != null && book.IsAvailable())
                {
                    DateTime issueDate = DateTime.Today.AddDays(-25);

                    BookLoan loan = new BookLoan(
                        1002,
                        book.Id,
                        2,
                        librarianId,
                        issueDate,
                        DateTime.Today.AddDays(-11)
                    );

                    loan.RestoreState("Overdue");

                    book.DecreaseAvailableCopies();
                    library.Loans.Add(loan);

                    changed = true;
                }
            }

            // 3. Завершённая выдача
            if (!library.Loans.Any(l => l.Id == 1003))
            {
                Book book = library.Books.FirstOrDefault(
                    b => b.Id == 3);

                if (book != null)
                {
                    DateTime issueDate = DateTime.Today.AddDays(-30);

                    BookLoan loan = new BookLoan(
                        1003,
                        book.Id,
                        3,
                        librarianId,
                        issueDate,
                        DateTime.Today.AddDays(-16)
                    );

                    loan.ReturnDate = DateTime.Today.AddDays(-15);
                    loan.RestoreState("Completed");

                    library.Loans.Add(loan);

                    changed = true;
                }
            }

            return changed;
        }
    }
}
