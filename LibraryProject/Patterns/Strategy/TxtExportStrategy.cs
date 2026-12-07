
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using LibraryProject.Models;

namespace LibraryProject.Patterns.Strategy
{
    public class TxtExportStrategy : IExportStrategy
    {
        public void Export(object data, string filePath)
        {
            StringBuilder builder = new StringBuilder();

            if (data is List<Book>)
            {
                List<Book> books = (List<Book>)data;

                builder.AppendLine("СПИСОК КНИГ БИБЛИОТЕКИ");
                builder.AppendLine("====================");

                foreach (Book book in books)
                {
                    builder.AppendLine(
                        "ID: " + book.Id +
                        "\nНазвание: " + book.Title +
                        "\nАвтор: " + book.Author +
                        "\nЖанр: " + book.Genre +
                        "\nГод издания: " + book.PublicationYear +
                        "\nВсего экземпляров: " + book.TotalCopies +
                        "\nДоступно: " + book.AvailableCopies);

                    builder.AppendLine("--------------------");
                }
            }
            else if (data is List<Reader>)
            {
                List<Reader> readers = (List<Reader>)data;

                builder.AppendLine("СПИСОК ЧИТАТЕЛЕЙ");
                builder.AppendLine("====================");

                foreach (Reader reader in readers)
                {
                    builder.AppendLine(
                        "ID: " + reader.Id +
                        "\nФИО: " + reader.FullName +
                        "\nНомер билета: " + reader.TicketNumber +
                        "\nТелефон: " + reader.Phone +
                        "\nEmail: " + reader.Email);

                    builder.AppendLine("--------------------");
                }
            }
            else if (data is List<BookLoan>)
            {
                List<BookLoan> loans = (List<BookLoan>)data;

                builder.AppendLine("СПИСОК ВЫДАЧ КНИГ");
                builder.AppendLine("====================");

                foreach (BookLoan loan in loans)
                {
                    builder.AppendLine(
                        "ID выдачи: " + loan.Id +
                        "\nID книги: " + loan.BookId +
                        "\nID читателя: " + loan.ReaderId +
                        "\nДата выдачи: " +
                        loan.IssueDate.ToString("dd.MM.yyyy") +
                        "\nСрок возврата: " +
                        loan.DueDate.ToString("dd.MM.yyyy") +
                        "\nДата возврата: " +
                        (loan.ReturnDate.HasValue
                            ? loan.ReturnDate.Value.ToString("dd.MM.yyyy")
                            : "Не возвращена") +
                        "\nСтатус: " + loan.Status);

                    builder.AppendLine("--------------------");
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
    }
}
