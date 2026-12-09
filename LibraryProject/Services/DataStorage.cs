
using System;
using System.IO;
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

            // Восстанавливаем состояния выдач
            if (library.Loans != null)
            {
                foreach (BookLoan loan in library.Loans)
                {
                    if (string.IsNullOrEmpty(loan.Status))
                        loan.RestoreState("Active");
                    else
                        loan.RestoreState(loan.Status);

                    loan.CheckOverdue(DateTime.Today);
                }
            }

            return library;
        }
    }
}
