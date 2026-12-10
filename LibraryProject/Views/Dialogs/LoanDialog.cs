
using System;
using System.Linq;
using System.Windows.Forms;
using LibraryProject.Models;

namespace LibraryProject.Views.Dialogs
{
    public partial class LoanDialog : Form
    {
        public int SelectedBookId { get; private set; }
        public int SelectedReaderId { get; private set; }
        public int LoanDays { get; private set; }

        public LoanDialog(Library library)
        {
            InitializeComponent();

            if (library == null)
                throw new ArgumentNullException("library");

            LoadBooks(library);
            LoadReaders(library);

            btnSave.Click += btnSave_Click;
        }

        // Загрузка только книг со свободными экземплярами
        private void LoadBooks(Library library)
        {
            var availableBooks = library.Books
                .Where(book => book.IsAvailable())
                .ToList();

            cmbBook.DataSource = availableBooks;
            cmbBook.DisplayMember = "Title";
            cmbBook.ValueMember = "Id";
        }

        // Загрузка читателей
        private void LoadReaders(Library library)
        {
            cmbReader.DataSource = library.Readers.ToList();
            cmbReader.DisplayMember = "FullName";
            cmbReader.ValueMember = "Id";
        }

        // Подтверждение выдачи
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbBook.SelectedValue == null ||
                cmbReader.SelectedValue == null)
            {
                MessageBox.Show(
                    "Выберите книгу и читателя.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            SelectedBookId = Convert.ToInt32(
                cmbBook.SelectedValue
            );

            SelectedReaderId = Convert.ToInt32(
                cmbReader.SelectedValue
            );

            LoanDays = (int)numLoanDays.Value;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
