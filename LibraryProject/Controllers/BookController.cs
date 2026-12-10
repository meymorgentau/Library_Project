
using System;
using System.Collections.Generic;
using System.Linq;
using LibraryProject.Models;
using LibraryProject.Services;

namespace LibraryProject.Controllers
{
    public class BookController
    {
        private readonly Library library;
        private readonly DataStorage storage;

        public BookController(Library library, DataStorage storage)
        {
            this.library = library;
            this.storage = storage;
        }

        public List<Book> GetAllBooks()
        {
            return library.Books.ToList();
        }

        public Book GetBookById(int id)
        {
            return library.Books.FirstOrDefault(
                book => book.Id == id
            );
        }

        // Добавление книги
        public void AddBook(Book book)
        {
            ValidateBook(book);

            if (library.Books.Any(b => b.Id == book.Id))
                throw new InvalidOperationException(
                    "Книга с таким ID уже существует."
                );

            library.Books.Add(book);

            AddHistory(
                "Добавление книги",
                "Добавлена книга \"" + book.Title +
                "\". Автор: " + book.Author +
                ". Количество экземпляров: " + book.TotalCopies
            );

            SaveChanges();
        }

        // Редактирование книги
        public void UpdateBook(Book updatedBook)
        {
            ValidateBook(updatedBook);

            Book existingBook = GetBookById(updatedBook.Id);

            if (existingBook == null)
                throw new InvalidOperationException(
                    "Книга не найдена."
                );

            List<string> changes = new List<string>();

            if (existingBook.Title != updatedBook.Title)
                changes.Add("название: \"" + existingBook.Title +
                    "\" → \"" + updatedBook.Title + "\"");

            if (existingBook.Author != updatedBook.Author)
                changes.Add("автор: \"" + existingBook.Author +
                    "\" → \"" + updatedBook.Author + "\"");

            if (existingBook.Genre != updatedBook.Genre)
                changes.Add("жанр: \"" + existingBook.Genre +
                    "\" → \"" + updatedBook.Genre + "\"");

            if (existingBook.PublicationYear != updatedBook.PublicationYear)
                changes.Add("год издания: " + existingBook.PublicationYear +
                    " → " + updatedBook.PublicationYear);

            if (existingBook.TotalCopies != updatedBook.TotalCopies)
                changes.Add("количество экземпляров: " +
                    existingBook.TotalCopies +
                    " → " + updatedBook.TotalCopies);

            existingBook.Title = updatedBook.Title;
            existingBook.Author = updatedBook.Author;
            existingBook.Genre = updatedBook.Genre;
            existingBook.PublicationYear =
                updatedBook.PublicationYear;

            existingBook.SetTotalCopies(
                updatedBook.TotalCopies
            );

            if (changes.Count > 0)
            {
                AddHistory(
                    "Редактирование книги",
                    "Изменена книга \"" + existingBook.Title +
                    "\". " + string.Join("; ", changes)
                );
            }

            SaveChanges();
        }

        // Удаление книги
        public void DeleteBook(int id)
        {
            Book book = GetBookById(id);

            if (book == null)
                throw new InvalidOperationException(
                    "Книга не найдена."
                );

            bool hasActiveLoans = library.Loans.Any(
                loan => loan.BookId == id &&
                        loan.ReturnDate == null
            );

            if (hasActiveLoans)
                throw new InvalidOperationException(
                    "Нельзя удалить книгу, пока есть активные выдачи."
                );

            AddHistory(
                "Удаление книги",
                "Удалена книга \"" + book.Title +
                "\". Автор: " + book.Author
            );

            library.Books.Remove(book);

            SaveChanges();
        }

        // Добавление записи в историю
        private void AddHistory(string action, string description)
        {
            int newId = library.History.Count == 0
                ? 1
                : library.History.Max(h => h.Id) + 1;

            string librarianName = library.Librarians.Count > 0
                ? library.Librarians[0].FullName
                : "Неизвестный библиотекарь";

            HistoryEntry entry = new HistoryEntry(
                newId,
                action,
                description,
                DateTime.Now,
                librarianName
            );

            library.History.Add(entry);
        }

        private void ValidateBook(Book book)
        {
            if (book == null)
                throw new ArgumentNullException("book");

            if (string.IsNullOrWhiteSpace(book.Title))
                throw new ArgumentException(
                    "Введите название книги."
                );

            if (string.IsNullOrWhiteSpace(book.Author))
                throw new ArgumentException(
                    "Введите автора книги."
                );

            if (string.IsNullOrWhiteSpace(book.Genre))
                throw new ArgumentException(
                    "Укажите жанр книги."
                );

            if (book.PublicationYear <= 0 ||
                book.PublicationYear > DateTime.Now.Year)
                throw new ArgumentException(
                    "Некорректный год издания."
                );

            if (book.TotalCopies < 0)
                throw new ArgumentException(
                    "Количество экземпляров не может быть отрицательным."
                );
        }

        private void SaveChanges()
        {
            storage.Save(library);
            library.OnDataChanged();
        }
    }
}
