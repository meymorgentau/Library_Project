
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibraryProject.Models;

namespace LibraryProject.Views.Dialogs
{
    public partial class ReturnBookDialog : Form
    {
        public int LoanId { get; private set; }

        public ReturnBookDialog(
            BookLoan loan,
            Book book,
            Reader reader)
        {
            InitializeComponent();

            if (loan == null)
                throw new ArgumentNullException("loan");

            if (book == null)
                throw new ArgumentNullException("book");

            if (reader == null)
                throw new ArgumentNullException("reader");

            LoanId = loan.Id;

            lblBookInfo.Text = "Книга: " + book.Title;
            lblReaderInfo.Text = "Читатель: " + reader.FullName;

            lblIssueDate.Text =
                "Дата выдачи: " +
                loan.IssueDate.ToString("dd.MM.yyyy");

            lblDueDate.Text =
                "Вернуть до: " +
                loan.DueDate.ToString("dd.MM.yyyy");

            btnConfirmReturn.Click += btnConfirmReturn_Click;
        }

        private void btnConfirmReturn_Click(
            object sender,
            EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
