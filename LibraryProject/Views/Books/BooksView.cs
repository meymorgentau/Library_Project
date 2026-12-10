
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

using LibraryProject.Controllers;
using LibraryProject.Models;
using LibraryProject.Patterns.Observer;
using LibraryProject.Patterns.Strategy.Sorting;
using LibraryProject.Views.Dialogs;

namespace LibraryProject.Views.Books
{
    public partial class BooksView : UserControl, ILibraryObserver
    {
        private readonly BookController bookController;
        private readonly BookSortController sortController;
        private readonly Library library;

        private bool isCardView = false;
        private int selectedBookId = -1;

        public BooksView(BookController controller, Library library)
        {
            InitializeComponent();

            if (controller == null)
                throw new ArgumentNullException("controller");

            if (library == null)
                throw new ArgumentNullException("library");

            bookController = controller;
            this.library = library;

            sortController = new BookSortController();

            // Подписка на изменения библиотеки
            this.library.Attach(this);

            // Отписка при уничтожении представления
            Disposed += BooksView_Disposed;

            // Настройки таблицы
            dgvBooks.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvBooks.MultiSelect = false;
            dgvBooks.ReadOnly = true;
            dgvBooks.AllowUserToAddRows = false;

            // Начальный вариант сортировки
            if (cmbBookSort.Items.Count > 0)
                cmbBookSort.SelectedIndex = 0;

            // Подключение кнопок
            btnAddBook.Click += btnAddBook_Click;
            btnEditBook.Click += btnEditBook_Click;
            btnDeleteBook.Click += btnDeleteBook_Click;

            // Поиск и сортировка
            txtBookSearch.TextChanged += txtBookSearch_TextChanged;
            cmbBookSort.SelectedIndexChanged +=
                cmbBookSort_SelectedIndexChanged;

            // Переключение видов
            btnTableView.Click += btnTableView_Click;
            btnCardView.Click += btnCardView_Click;

            RefreshBooks();
        }

        // Получение уведомления от библиотеки
        public void Update()
        {
            if (IsDisposed || Disposing)
                return;

            RefreshBooks();
        }

        // Отписка от Observer
        private void BooksView_Disposed(object sender, EventArgs e)
        {
            library.Detach(this);
        }

        // Получение книг с учетом поиска и сортировки
        private List<Book> GetDisplayedBooks()
        {
            List<Book> books = bookController.GetAllBooks();

            string query = txtBookSearch.Text.Trim();

            // Поиск по названию, автору и жанру
            if (!string.IsNullOrWhiteSpace(query))
            {
                books = books.Where(book =>
                    (book.Title != null &&
                     book.Title.IndexOf(
                         query,
                         StringComparison.OrdinalIgnoreCase) >= 0)

                    ||

                    (book.Author != null &&
                     book.Author.IndexOf(
                         query,
                         StringComparison.OrdinalIgnoreCase) >= 0)

                    ||

                    (book.Genre != null &&
                     book.Genre.IndexOf(
                         query,
                         StringComparison.OrdinalIgnoreCase) >= 0)
                ).ToList();
            }

            // Выбор стратегии сортировки
            switch (cmbBookSort.SelectedIndex)
            {
                case 1:
                    sortController.SetStrategy(
                        new SortByTitleStrategy());
                    break;

                case 2:
                    sortController.SetStrategy(
                        new SortByAuthorStrategy());
                    break;

                case 3:
                    sortController.SetStrategy(
                        new SortByYearStrategy());
                    break;

                case 4:
                    sortController.SetStrategy(
                        new SortByCopiesStrategy());
                    break;

                default:
                    return books;
            }

            return sortController.SortBooks(books, true);
        }

        // Обновление таблицы и карточек
        private void RefreshBooks()
        {
            List<Book> books = GetDisplayedBooks();

            selectedBookId = -1;

            // Обновление таблицы
            dgvBooks.DataSource = null;
            dgvBooks.AutoGenerateColumns = true;
            dgvBooks.DataSource = books;

            if (dgvBooks.Columns.Contains("Id"))
                dgvBooks.Columns["Id"].Visible = false;

            if (dgvBooks.Columns.Contains("Title"))
                dgvBooks.Columns["Title"].HeaderText = "Название";

            if (dgvBooks.Columns.Contains("Author"))
                dgvBooks.Columns["Author"].HeaderText = "Автор";

            if (dgvBooks.Columns.Contains("Genre"))
                dgvBooks.Columns["Genre"].HeaderText = "Жанр";

            if (dgvBooks.Columns.Contains("PublicationYear"))
                dgvBooks.Columns["PublicationYear"].HeaderText =
                    "Год издания";

            if (dgvBooks.Columns.Contains("TotalCopies"))
                dgvBooks.Columns["TotalCopies"].HeaderText =
                    "Всего экземпляров";

            if (dgvBooks.Columns.Contains("AvailableCopies"))
                dgvBooks.Columns["AvailableCopies"].HeaderText =
                    "Доступно";

            dgvBooks.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvBooks.ClearSelection();

            // Обновление карточек
            RefreshBookCards(books);

            // Счетчик книг
            lblBookCount.Text =
                "Книжных наименований: " + books.Count;

            // Отображение выбранного вида
            dgvBooks.Visible = !isCardView;
            flpBookCards.Visible = isCardView;
        }

        // Создание карточек книг
        private void RefreshBookCards(List<Book> books)
        {
            while (flpBookCards.Controls.Count > 0)
            {
                Control control = flpBookCards.Controls[0];

                flpBookCards.Controls.Remove(control);
                control.Dispose();
            }

            foreach (Book book in books)
            {
                BookCardView card = new BookCardView();

                card.SetBook(book);

                // Подключаем выбор карточки
                card.CardClicked += BookCard_CardClicked;

                flpBookCards.Controls.Add(card);
            }
        }

        // Выбор карточки книги
        private void BookCard_CardClicked(
            object sender,
            EventArgs e)
        {
            BookCardView selectedCard = sender as BookCardView;

            if (selectedCard == null)
                return;

            selectedBookId = selectedCard.BookId;

            // Снимаем выделение со всех карточек
            foreach (Control control in flpBookCards.Controls)
            {
                BookCardView card = control as BookCardView;

                if (card != null)
                {
                    card.SetSelected(
                        card.BookId == selectedBookId
                    );
                }
            }
        }

        // Получение ID выбранной книги
        private int GetSelectedBookId()
        {
            if (isCardView)
            {
                return selectedBookId;
            }

            if (dgvBooks.SelectedRows.Count == 0)
                return -1;

            return Convert.ToInt32(
                dgvBooks.SelectedRows[0].Cells["Id"].Value
            );
        }

        // Поиск
        private void txtBookSearch_TextChanged(
            object sender,
            EventArgs e)
        {
            RefreshBooks();
        }

        // Сортировка
        private void cmbBookSort_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            RefreshBooks();
        }

        // Переключение на таблицу
        private void btnTableView_Click(
            object sender,
            EventArgs e)
        {
            isCardView = false;

            btnTableView.BackColor =
                Color.FromArgb(185, 121, 145);

            btnTableView.ForeColor = Color.White;

            btnCardView.BackColor =
                Color.FromArgb(246, 220, 229);

            btnCardView.ForeColor =
                Color.FromArgb(104, 70, 83);

            RefreshBooks();
        }

        // Переключение на карточки
        private void btnCardView_Click(
            object sender,
            EventArgs e)
        {
            isCardView = true;

            btnCardView.BackColor =
                Color.FromArgb(185, 121, 145);

            btnCardView.ForeColor = Color.White;

            btnTableView.BackColor =
                Color.FromArgb(246, 220, 229);

            btnTableView.ForeColor =
                Color.FromArgb(104, 70, 83);

            RefreshBooks();
        }

        // Добавление книги
        private void btnAddBook_Click(
            object sender,
            EventArgs e)
        {
            using (BookDialog dialog = new BookDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Book newBook = dialog.BookResult;

                        List<Book> books =
                            bookController.GetAllBooks();

                        newBook.Id = books.Count == 0
                            ? 1
                            : books.Max(book => book.Id) + 1;

                        bookController.AddBook(newBook);

                        RefreshBooks();

                        MessageBox.Show(
                            "Книга успешно добавлена!",
                            "Добавление книги",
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

        // Редактирование книги
        private void btnEditBook_Click(
            object sender,
            EventArgs e)
        {
            int bookId = GetSelectedBookId();

            if (bookId == -1)
            {
                MessageBox.Show(
                    "Сначала выберите книгу.",
                    "Редактирование",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                Book selectedBook =
                    bookController.GetBookById(bookId);

                if (selectedBook == null)
                {
                    MessageBox.Show(
                        "Книга не найдена.",
                        "Редактирование",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                using (BookDialog dialog =
                    new BookDialog(selectedBook))
                {
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        bookController.UpdateBook(
                            dialog.BookResult
                        );

                        RefreshBooks();

                        MessageBox.Show(
                            "Информация о книге успешно обновлена!",
                            "Редактирование",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                }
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

        // Удаление книги
        private void btnDeleteBook_Click(
            object sender,
            EventArgs e)
        {
            int bookId = GetSelectedBookId();

            if (bookId == -1)
            {
                MessageBox.Show(
                    "Сначала выберите книгу.",
                    "Удаление книги",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult result = MessageBox.Show(
                "Вы действительно хотите удалить выбранную книгу?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                bookController.DeleteBook(bookId);

                RefreshBooks();

                MessageBox.Show(
                    "Книга успешно удалена!",
                    "Удаление книги",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка удаления",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void BooksView_Load(
            object sender,
            EventArgs e)
        {
        }
    }
}
