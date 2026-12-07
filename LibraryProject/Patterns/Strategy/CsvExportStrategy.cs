
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using LibraryProject.Models;

namespace LibraryProject.Patterns.Strategy
{
    public class CsvExportStrategy : IExportStrategy
    {
        public void Export(object data, string filePath)
        {
            StringBuilder builder = new StringBuilder();

            if (data is List<Book>)
            {
                List<Book> books = (List<Book>)data;

                builder.AppendLine(
                    "ID;Название;Автор;Жанр;Год издания;Всего экземпляров;Доступно");

                foreach (Book book in books)
                {
                    builder.AppendLine(
                        book.Id + ";" +
                        Format(book.Title) + ";" +
                        Format(book.Author) + ";" +
                        Format(book.Genre) + ";" +
                        book.PublicationYear + ";" +
                        book.TotalCopies + ";" +
                        book.AvailableCopies);
                }
            }
            else if (data is List<Reader>)
            {
                List<Reader> readers = (List<Reader>)data;

                builder.AppendLine(
                    "ID;ФИО;Номер билета;Телефон;Email");

                foreach (Reader reader in readers)
                {
                    builder.AppendLine(
                        reader.Id + ";" +
                        Format(reader.FullName) + ";" +
                        Format(reader.TicketNumber) + ";" +
                        Format(reader.Phone) + ";" +
                        Format(reader.Email));
                }
            }
            else if (data is List<BookLoan>)
            {
                List<BookLoan> loans = (List<BookLoan>)data;

                builder.AppendLine(
                    "ID;ID книги;ID читателя;ID библиотекаря;" +
                    "Дата выдачи;Срок возврата;Дата возврата;Статус");

                foreach (BookLoan loan in loans)
                {
                    builder.AppendLine(
                        loan.Id + ";" +
                        loan.BookId + ";" +
                        loan.ReaderId + ";" +
                        loan.LibrarianId + ";" +
                        loan.IssueDate.ToString("dd.MM.yyyy") + ";" +
                        loan.DueDate.ToString("dd.MM.yyyy") + ";" +
                        (loan.ReturnDate.HasValue
                            ? loan.ReturnDate.Value.ToString("dd.MM.yyyy")
                            : "") + ";" +
                        loan.Status);
                }
            }
            else
            {
                throw new ArgumentException(
                    "Неподдерживаемый тип данных для экспорта.");
            }

            File.WriteAllText(
                filePath,
                builder.ToString(),
                Encoding.UTF8);
        }

        // Обработка значений для корректного CSV
        private string Format(string value)
        {
            if (string.IsNullOrEmpty(value))
                return "";

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
