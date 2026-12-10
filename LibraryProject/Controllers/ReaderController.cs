
using System;
using System.Collections.Generic;
using System.Linq;
using LibraryProject.Models;
using LibraryProject.Services;

namespace LibraryProject.Controllers
{
    public class ReaderController
    {
        private readonly Library library;
        private readonly DataStorage storage;

        public ReaderController(Library library, DataStorage storage)
        {
            this.library = library;
            this.storage = storage;
        }

        public List<Reader> GetAllReaders()
        {
            return library.Readers.ToList();
        }

        public Reader GetReaderById(int id)
        {
            return library.Readers.FirstOrDefault(
                reader => reader.Id == id
            );
        }

        // Добавление читателя
        public void AddReader(Reader reader)
        {
            ValidateReader(reader);

            if (library.Readers.Any(r => r.Id == reader.Id))
                throw new InvalidOperationException(
                    "Читатель с таким ID уже существует."
                );

            if (library.Readers.Any(
                r => r.TicketNumber == reader.TicketNumber))
                throw new InvalidOperationException(
                    "Читатель с таким номером билета уже существует."
                );

            library.Readers.Add(reader);

            AddHistory(
                "Добавление читателя",
                "Добавлен читатель \"" + reader.FullName +
                "\". Номер билета: " + reader.TicketNumber
            );

            SaveChanges();
        }

        // Редактирование читателя
        public void UpdateReader(Reader updatedReader)
        {
            ValidateReader(updatedReader);

            Reader existingReader =
                GetReaderById(updatedReader.Id);

            if (existingReader == null)
                throw new InvalidOperationException(
                    "Читатель не найден."
                );

            if (library.Readers.Any(
                r => r.Id != updatedReader.Id &&
                     r.TicketNumber == updatedReader.TicketNumber))
                throw new InvalidOperationException(
                    "Этот номер читательского билета уже используется."
                );

            List<string> changes = new List<string>();

            if (existingReader.FullName != updatedReader.FullName)
                changes.Add("ФИО: \"" + existingReader.FullName +
                    "\" → \"" + updatedReader.FullName + "\"");

            if (existingReader.TicketNumber != updatedReader.TicketNumber)
                changes.Add("номер билета: " +
                    existingReader.TicketNumber +
                    " → " + updatedReader.TicketNumber);

            if (existingReader.Phone != updatedReader.Phone)
                changes.Add("телефон: " +
                    (string.IsNullOrEmpty(existingReader.Phone)
                        ? "не указан" : existingReader.Phone) +
                    " → " +
                    (string.IsNullOrEmpty(updatedReader.Phone)
                        ? "не указан" : updatedReader.Phone));

            if (existingReader.Email != updatedReader.Email)
                changes.Add("электронная почта: " +
                    (string.IsNullOrEmpty(existingReader.Email)
                        ? "не указана" : existingReader.Email) +
                    " → " +
                    (string.IsNullOrEmpty(updatedReader.Email)
                        ? "не указана" : updatedReader.Email));

            existingReader.FullName = updatedReader.FullName;
            existingReader.TicketNumber = updatedReader.TicketNumber;
            existingReader.Phone = updatedReader.Phone;
            existingReader.Email = updatedReader.Email;

            if (changes.Count > 0)
            {
                AddHistory(
                    "Редактирование читателя",
                    "Изменён читатель \"" + existingReader.FullName +
                    "\". " + string.Join("; ", changes)
                );
            }

            SaveChanges();
        }

        // Удаление читателя
        public void DeleteReader(int id)
        {
            Reader reader = GetReaderById(id);

            if (reader == null)
                throw new InvalidOperationException(
                    "Читатель не найден."
                );

            bool hasActiveLoans = library.Loans.Any(
                loan => loan.ReaderId == id &&
                        loan.ReturnDate == null
            );

            if (hasActiveLoans)
                throw new InvalidOperationException(
                    "Нельзя удалить читателя с активными выдачами."
                );

            AddHistory(
                "Удаление читателя",
                "Удалён читатель \"" + reader.FullName +
                "\". Номер билета: " + reader.TicketNumber
            );

            library.Readers.Remove(reader);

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

        private void ValidateReader(Reader reader)
        {
            if (reader == null)
                throw new ArgumentNullException("reader");

            if (string.IsNullOrWhiteSpace(reader.FullName))
                throw new ArgumentException(
                    "Введите ФИО читателя."
                );

            if (string.IsNullOrWhiteSpace(reader.TicketNumber))
                throw new ArgumentException(
                    "Введите номер читательского билета."
                );
        }

        private void SaveChanges()
        {
            storage.Save(library);
            library.OnDataChanged();
        }
    }
}
