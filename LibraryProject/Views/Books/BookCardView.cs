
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

        public BookCardView()
        {
            InitializeComponent();

            Size = new Size(300, 250);

            lblBookTitle.Location = new Point(12, 10);
            lblBookTitle.Size = new Size(274, 60);
            lblBookTitle.AutoSize = false;
            lblBookTitle.AutoEllipsis = true;
            lblBookTitle.TextAlign = ContentAlignment.MiddleCenter;

            lblBookAuthor.Location = new Point(12, 78);
            lblBookAuthor.Size = new Size(274, 25);

            lblBookGenre.Location = new Point(12, 108);
            lblBookGenre.Size = new Size(274, 22);

            lblBookYear.Location = new Point(12, 136);
            lblBookYear.Size = new Size(274, 22);

            lblTotalCopies.Location = new Point(12, 169);
            lblTotalCopies.Size = new Size(274, 22);

            lblAvailableCopies.Location = new Point(12, 198);
            lblAvailableCopies.Size = new Size(274, 25);

            Click += CardElement_Click;

            lblBookTitle.Click += CardElement_Click;
            lblBookAuthor.Click += CardElement_Click;
            lblBookGenre.Click += CardElement_Click;
            lblBookYear.Click += CardElement_Click;
            lblTotalCopies.Click += CardElement_Click;
            lblAvailableCopies.Click += CardElement_Click;

            SetSelected(false);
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

        public void SetSelected(bool selected)
        {
            if (selected)
            {
                BackColor = Color.FromArgb(252, 234, 240);
                BorderStyle = BorderStyle.Fixed3D;
            }
            else
            {
                BackColor = Color.White;
                BorderStyle = BorderStyle.FixedSingle;
            }
        }

        private void CardElement_Click(object sender, EventArgs e)
        {
            CardClicked?.Invoke(this, EventArgs.Empty);
        }
    }
}
