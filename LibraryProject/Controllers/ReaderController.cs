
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

            SaveChanges();
        }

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

            existingReader.FullName = updatedReader.FullName;
            existingReader.TicketNumber = updatedReader.TicketNumber;
            existingReader.Phone = updatedReader.Phone;
            existingReader.Email = updatedReader.Email;

            SaveChanges();
        }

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

            library.Readers.Remove(reader);

            SaveChanges();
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
