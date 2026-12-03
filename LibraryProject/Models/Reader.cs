
namespace LibraryProject.Models
{
    public class Reader
    {
        // Уникальный идентификатор читателя
        public int Id { get; set; }

        // ФИО читателя
        public string FullName { get; set; }

        // Номер читательского билета
        public string TicketNumber { get; set; }

        // Контактная информация
        public string Phone { get; set; }
        public string Email { get; set; }

        public Reader()
        {
        }

        public Reader(int id, string fullName,
                      string ticketNumber,
                      string phone, string email)
        {
            Id = id;
            FullName = fullName;
            TicketNumber = ticketNumber;
            Phone = phone;
            Email = email;
        }
    }
}
