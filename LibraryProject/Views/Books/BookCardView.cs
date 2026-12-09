
using System;
using System.Windows.Forms;
using LibraryProject.Models;

namespace LibraryProject.Views.Books
{
    public partial class BookCardView : UserControl
    {
        public BookCardView()
        {
            InitializeComponent();
        }

        public void SetBook(Book book)
        {
            if (book == null)
                throw new ArgumentNullException("book");

            lblBookTitle.Text = book.Title;
            lblBookAuthor.Text = "Автор: " + book.Author;
            lblBookGenre.Text = "Жанр: " + book.Genre;
            lblBookYear.Text = "Год издания: " + book.PublicationYear;
            lblTotalCopies.Text = "Всего экземпляров: " + book.TotalCopies;
            lblAvailableCopies.Text = "Доступно: " + book.AvailableCopies;
        }
    }
}
