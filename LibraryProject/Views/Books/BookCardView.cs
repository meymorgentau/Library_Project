
using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryProject.Models;

namespace LibraryProject.Views.Books
{
    public partial class BookCardView : UserControl
    {
        public event EventHandler CardClicked;

        public int BookId { get; private set; }

        private Color normalBackColor;

        public BookCardView()
        {
            InitializeComponent();

            // Запоминаем первоначальный цвет карточки
            normalBackColor = BackColor;

            // Подключаем обработчики нажатия
            Click += CardElement_Click;

            lblBookTitle.Click += CardElement_Click;
            lblBookAuthor.Click += CardElement_Click;
            lblBookGenre.Click += CardElement_Click;
            lblBookYear.Click += CardElement_Click;
            lblTotalCopies.Click += CardElement_Click;
            lblAvailableCopies.Click += CardElement_Click;
        }

        public void SetBook(Book book)
        {
            if (book == null)
                throw new ArgumentNullException("book");

            BookId = book.Id;

            lblBookTitle.Text = book.Title;
            lblBookAuthor.Text = "Автор: " + book.Author;
            lblBookGenre.Text = "Жанр: " + book.Genre;
            lblBookYear.Text =
                "Год издания: " + book.PublicationYear;

            lblTotalCopies.Text =
                "Всего экземпляров: " + book.TotalCopies;

            lblAvailableCopies.Text =
                "Доступно: " + book.AvailableCopies;
        }

        // Выделение выбранной карточки
        public void SetSelected(bool selected)
        {
            if (selected)
            {
                BackColor = Color.FromArgb(252, 234, 240);
                BorderStyle = BorderStyle.Fixed3D;
            }
            else
            {
                BackColor = normalBackColor;
                BorderStyle = BorderStyle.None;
            }
        }

        private void CardElement_Click(object sender, EventArgs e)
        {
            CardClicked?.Invoke(this, EventArgs.Empty);
        }
    }
}
