
using System;
using System.Windows.Forms;
using LibraryProject.Models;

namespace LibraryProject.Views.Dialogs
{
    public partial class BookDialog : Form
    {
        public Book BookResult { get; private set; }

        private int bookId;

        public BookDialog(Book book = null)
        {
            InitializeComponent();

            if (book == null)
            {
                lblDialogTitle.Text = "Добавление книги";
                bookId = 0;
            }
            else
            {
                lblDialogTitle.Text = "Редактирование книги";

                bookId = book.Id;

                txtTitle.Text = book.Title;
                txtAuthor.Text = book.Author;
                txtGenre.Text = book.Genre;
                txtYear.Text = book.PublicationYear.ToString();
                txtTotalCopies.Text = book.TotalCopies.ToString();
            }

            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string author = txtAuthor.Text.Trim();
            string genre = txtGenre.Text.Trim();

            int year;
            int totalCopies;

            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(author) ||
                string.IsNullOrWhiteSpace(genre))
            {
                MessageBox.Show(
                    "Заполните все текстовые поля.",
                    "Проверка данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (!int.TryParse(txtYear.Text, out year))
            {
                MessageBox.Show(
                    "Введите корректный год издания.",
                    "Проверка данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (!int.TryParse(txtTotalCopies.Text, out totalCopies))
            {
                MessageBox.Show(
                    "Введите корректное количество экземпляров.",
                    "Проверка данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            BookResult = new Book(
                bookId,
                title,
                author,
                genre,
                year,
                totalCopies
            );

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
