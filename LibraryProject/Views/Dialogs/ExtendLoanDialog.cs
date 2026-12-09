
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
    public partial class ExtendLoanDialog : Form
    {
        public int LoanId { get; private set; }
        public int ExtensionDays { get; private set; }

        public ExtendLoanDialog(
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

            lblCurrentDueDate.Text =
                "Текущая дата возврата: " +
                loan.DueDate.ToString("dd.MM.yyyy");

            btnConfirmExtension.Click += btnConfirmExtension_Click;
        }

        private void btnConfirmExtension_Click(
            object sender,
            EventArgs e)
        {
            ExtensionDays = (int)numExtensionDays.Value;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
