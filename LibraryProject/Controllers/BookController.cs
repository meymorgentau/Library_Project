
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

        public void AddBook(Book book)
        {
            ValidateBook(book);

            if (library.Books.Any(b => b.Id == book.Id))
                throw new InvalidOperationException(
                    "Книга с таким ID уже существует."
                );

            library.Books.Add(book);

            SaveChanges();
        }

        public void UpdateBook(Book updatedBook)
        {
            ValidateBook(updatedBook);

            Book existingBook = GetBookById(updatedBook.Id);

            if (existingBook == null)
                throw new InvalidOperationException(
                    "Книга не найдена."
                );

            existingBook.Title = updatedBook.Title;
            existingBook.Author = updatedBook.Author;
            existingBook.Genre = updatedBook.Genre;
            existingBook.PublicationYear =
                updatedBook.PublicationYear;

            existingBook.SetTotalCopies(
                updatedBook.TotalCopies
            );

            SaveChanges();
        }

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

            library.Books.Remove(book);

            SaveChanges();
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
