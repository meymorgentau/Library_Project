
using System;
using System.Windows.Forms;
using LibraryProject.Models;

namespace LibraryProject.Views.Dialogs
{
    public partial class ReaderDialog : Form
    {
        public Reader ReaderResult { get; private set; }

        private int readerId;

        public ReaderDialog(Reader reader = null, int newReaderId = 0)
        {
            InitializeComponent();

            if (reader == null)
            {
                lblDialogTitle.Text = "Добавление читателя";
                readerId = newReaderId;
            }
            else
            {
                lblDialogTitle.Text = "Редактирование читателя";

                readerId = reader.Id;

                txtFullName.Text = reader.FullName;
                txtTicketNumber.Text = reader.TicketNumber;
                txtPhone.Text = reader.Phone;
                txtEmail.Text = reader.Email;
            }

            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string ticketNumber = txtTicketNumber.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(ticketNumber))
            {
                MessageBox.Show(
                    "Введите ФИО читателя и номер читательского билета.",
                    "Проверка данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            ReaderResult = new Reader(
                readerId,
                fullName,
                ticketNumber,
                phone,
                email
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
