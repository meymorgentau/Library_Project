namespace LibraryProject.Models
{
    public class Librarian
    {
        // Уникальный идентификатор библиотекаря
        public int Id { get; set; }

        // ФИО библиотекаря
        public string FullName { get; set; }

        // Должность
        public string Position { get; set; }

        public Librarian()
        {
        }

        public Librarian(int id, string fullName, string position)
        {
            Id = id;
            FullName = fullName;
            Position = position;
        }
    }
}
