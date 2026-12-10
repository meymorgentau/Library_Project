
using System;
using System.Linq;
using System.Windows.Forms;
using LibraryProject.Models;
using LibraryProject.Controllers;
using LibraryProject.Views.Dialogs;

namespace LibraryProject.Views.Loans
{
    public partial class LoansView : UserControl
    {
        private Library library;
        private LoanController controller;

        public LoansView(Library library, LoanController controller)
        {
            InitializeComponent();

            this.library = library;
            this.controller = controller;

            if (library == null)
                throw new ArgumentNullException("library");

            if (controller == null)
                throw new ArgumentNullException("controller");

            cmbLoanStatus.SelectedIndex = 0;

            txtLoanSearch.TextChanged += txtLoanSearch_TextChanged;
            cmbLoanStatus.SelectedIndexChanged += cmbLoanStatus_SelectedIndexChanged;

            btnIssueBook.Click += btnIssueBook_Click;
            btnReturnBook.Click += btnReturnBook_Click;
            btnExtendLoan.Click += btnExtendLoan_Click;

            controller.CheckOverdueLoans();
            RefreshLoans();
        }

        // Обновление таблицы выдач
        private void RefreshLoans()
        {
            var loans = controller.GetAllLoans();

            var rows = loans.Select(loan =>
            {
                Book book = library.Books.FirstOrDefault(
                    b => b.Id == loan.BookId);

                Reader reader = library.Readers.FirstOrDefault(
                    r => r.Id == loan.ReaderId);

                string statusText;

                switch (loan.Status)
                {
                    case "Active":
                        statusText = "Активна";
                        break;

                    case "Overdue":
                        statusText = "Просрочена";
                        break;

                    case "Completed":
                        statusText = "Завершена";
                        break;

                    default:
                        statusText = loan.Status;
                        break;
                }

                return new
                {
                    Id = loan.Id,
                    BookTitle = book == null ? "Книга не найдена" : book.Title,
                    ReaderName = reader == null ? "Читатель не найден" : reader.FullName,
                    IssueDate = loan.IssueDate.ToString("dd.MM.yyyy"),
                    DueDate = loan.DueDate.ToString("dd.MM.yyyy"),
                    ReturnDate = loan.ReturnDate.HasValue
                        ? loan.ReturnDate.Value.ToString("dd.MM.yyyy")
                        : "—",
                    Status = statusText
                };
            }).ToList();

            string search = txtLoanSearch.Text.Trim().ToLower();

            if (!string.IsNullOrWhiteSpace(search))
            {
                rows = rows.Where(row =>
                    row.BookTitle.ToLower().Contains(search) ||
                    row.ReaderName.ToLower().Contains(search)
                ).ToList();
            }

            string selectedStatus = cmbLoanStatus.Text;

            if (selectedStatus == "Активные")
                rows = rows.Where(row => row.Status == "Активна").ToList();

            else if (selectedStatus == "Просроченные")
                rows = rows.Where(row => row.Status == "Просрочена").ToList();

            else if (selectedStatus == "Завершённые")
                rows = rows.Where(row => row.Status == "Завершена").ToList();

            dgvLoans.AutoGenerateColumns = true;
            dgvLoans.DataSource = null;
            dgvLoans.DataSource = rows;

            if (dgvLoans.Columns["Id"] != null)
                dgvLoans.Columns["Id"].Visible = false;

            if (dgvLoans.Columns["BookTitle"] != null)
                dgvLoans.Columns["BookTitle"].HeaderText = "Название книги";

            if (dgvLoans.Columns["ReaderName"] != null)
                dgvLoans.Columns["ReaderName"].HeaderText = "Читатель";

            if (dgvLoans.Columns["IssueDate"] != null)
                dgvLoans.Columns["IssueDate"].HeaderText = "Дата выдачи";

            if (dgvLoans.Columns["DueDate"] != null)
                dgvLoans.Columns["DueDate"].HeaderText = "Вернуть до";

            if (dgvLoans.Columns["ReturnDate"] != null)
                dgvLoans.Columns["ReturnDate"].HeaderText = "Дата возврата";

            if (dgvLoans.Columns["Status"] != null)
                dgvLoans.Columns["Status"].HeaderText = "Статус";

            lblLoanCount.Text = "Найдено выдач: " + rows.Count;
        }

        // Поиск
        private void txtLoanSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshLoans();
        }

        // Фильтрация по статусу
        private void cmbLoanStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshLoans();
        }

        // Выдача книги
        private void btnIssueBook_Click(object sender, EventArgs e)
        {
            using (LoanDialog dialog = new LoanDialog(library))
            {
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    controller.IssueBook(
                        dialog.SelectedBookId,
                        dialog.SelectedReaderId,
                        dialog.LoanDays
                    );

                    controller.CheckOverdueLoans();
                    RefreshLoans();

                    MessageBox.Show(
                        "Книга успешно выдана читателю.",
                        "Выдача книги",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.Message,
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
        }

        // Получение выбранной выдачи
        private BookLoan GetSelectedLoan()
        {
            if (dgvLoans.CurrentRow == null ||
                dgvLoans.CurrentRow.Cells["Id"].Value == null)
            {
                MessageBox.Show(
                    "Сначала выберите выдачу в таблице.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return null;
            }

            int loanId = Convert.ToInt32(
                dgvLoans.CurrentRow.Cells["Id"].Value);

            return controller.GetAllLoans().FirstOrDefault(
                loan => loan.Id == loanId);
        }

        // Возврат книги
        private void btnReturnBook_Click(object sender, EventArgs e)
        {
            BookLoan loan = GetSelectedLoan();

            if (loan == null)
                return;

            Book book = library.Books.FirstOrDefault(
                b => b.Id == loan.BookId);

            Reader reader = library.Readers.FirstOrDefault(
                r => r.Id == loan.ReaderId);

            if (book == null || reader == null)
            {
                MessageBox.Show(
                    "Не удалось найти книгу или читателя.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            using (ReturnBookDialog dialog =
                new ReturnBookDialog(loan, book, reader))
            {
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    controller.ReturnBook(dialog.LoanId);

                    RefreshLoans();

                    MessageBox.Show(
                        "Книга успешно возвращена в библиотеку.",
                        "Возврат книги",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.Message,
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
        }

        // Продление срока выдачи
        private void btnExtendLoan_Click(object sender, EventArgs e)
        {
            BookLoan loan = GetSelectedLoan();

            if (loan == null)
                return;

            Book book = library.Books.FirstOrDefault(
                b => b.Id == loan.BookId);

            Reader reader = library.Readers.FirstOrDefault(
                r => r.Id == loan.ReaderId);

            if (book == null || reader == null)
            {
                MessageBox.Show(
                    "Не удалось найти книгу или читателя.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            using (ExtendLoanDialog dialog =
                new ExtendLoanDialog(loan, book, reader))
            {
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    controller.ExtendLoan(
                        dialog.LoanId,
                        dialog.ExtensionDays
                    );

                    RefreshLoans();

                    MessageBox.Show(
                        "Срок выдачи успешно продлён.",
                        "Продление выдачи",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.Message,
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
        }
    }
}
