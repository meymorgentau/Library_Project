
using System;
using Newtonsoft.Json;

namespace LibraryProject.Models
{
    public class Book
    {
        // Уникальный идентификатор книги
        public int Id { get; set; }

        // Основная информация о книге
        public string Title { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public int PublicationYear { get; set; }

        // Учёт количества экземпляров
        public int TotalCopies { get; private set; }
        public int AvailableCopies { get; private set; }

        public Book()
        {
        }

        // Конструктор для восстановления книги из JSON
        [JsonConstructor]
        public Book(
            int id,
            string title,
            string author,
            string genre,
            int publicationYear,
            int totalCopies,
            int availableCopies)
        {
            Id = id;
            Title = title;
            Author = author;
            Genre = genre;
            PublicationYear = publicationYear;

            TotalCopies = totalCopies;
            AvailableCopies = availableCopies;
        }

        // Конструктор для создания новой книги
        public Book(
            int id,
            string title,
            string author,
            string genre,
            int publicationYear,
            int totalCopies)
        {
            Id = id;
            Title = title;
            Author = author;
            Genre = genre;
            PublicationYear = publicationYear;

            TotalCopies = totalCopies;
            AvailableCopies = totalCopies;
        }

        // Проверка наличия свободных экземпляров
        public bool IsAvailable()
        {
            return AvailableCopies > 0;
        }

        // Уменьшение количества доступных экземпляров
        public void DecreaseAvailableCopies()
        {
            if (AvailableCopies <= 0)
                throw new InvalidOperationException(
                    "Нет доступных экземпляров книги.");

            AvailableCopies--;
        }

        // Увеличение количества доступных экземпляров
        public void IncreaseAvailableCopies()
        {
            if (AvailableCopies >= TotalCopies)
                throw new InvalidOperationException(
                    "Все экземпляры уже находятся в библиотеке.");

            AvailableCopies++;
        }

        // Изменение общего количества экземпляров
        public void SetTotalCopies(int newTotal)
        {
            if (newTotal < 0)
                throw new ArgumentException(
                    "Количество экземпляров не может быть отрицательным.");

            int issuedCopies = TotalCopies - AvailableCopies;

            if (newTotal < issuedCopies)
                throw new InvalidOperationException(
                    "Нельзя установить количество меньше числа выданных экземпляров.");

            TotalCopies = newTotal;
            AvailableCopies = newTotal - issuedCopies;
        }
    }
}
