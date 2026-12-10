
using System;
using System.Windows.Forms;

using LibraryProject.Models;
using LibraryProject.Services;
using LibraryProject.Controllers;

using LibraryProject.Views.Books;
using LibraryProject.Views.Readers;
using LibraryProject.Views.Loans;
using LibraryProject.Views.History;
using LibraryProject.Views.Notifications;
using LibraryProject.Views.Export;

namespace LibraryProject
{
    public partial class MainForm : Form
    {
        // Общие данные приложения
        private Library library;
        private DataStorage storage;

        // Контроллеры
        private BookController bookController;
        private ReaderController readerController;
        private LoanController loanController;
        private HistoryController historyController;
        private NotificationController notificationController;

        // Представления
        private BooksView booksView;
        private ReadersView readersView;
        private LoansView loansView;
        private HistoryView historyView;
        private NotificationsView notificationsView;
        private ExportView exportView;

        public MainForm()
        {
            InitializeComponent();

            // Создание хранилища и загрузка данных
            storage = new DataStorage();
            library = storage.Load();

            // Создание контроллеров
            bookController = new BookController(library, storage);
            readerController = new ReaderController(library, storage);
            loanController = new LoanController(library, storage);
            historyController = new HistoryController(library);
            notificationController = new NotificationController(library, storage);

            // Создание представлений
            booksView = new BooksView(bookController, library);
            readersView = new ReadersView(readerController);
            loansView = new LoansView(library, loanController);
            historyView = new HistoryView(historyController);
            notificationsView = new NotificationsView(notificationController);
            exportView = new ExportView(library);

            // При запуске открывается каталог книг
            ShowView(booksView);

            // Обработчики кнопок бокового меню
            btnBooks.Click += btnBooks_Click;
            btnReaders.Click += btnReaders_Click;
            btnLoans.Click += btnLoans_Click;
            btnHistory.Click += btnHistory_Click;
            btnNotifications.Click += btnNotifications_Click;
            btnExport.Click += btnExport_Click;
        }

        // Отображение выбранного раздела
        private void ShowView(UserControl view)
        {
            pnlContent.Controls.Clear();

            view.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(view);
        }

        private void btnBooks_Click(object sender, EventArgs e)
        {
            ShowView(booksView);
        }

        private void btnReaders_Click(object sender, EventArgs e)
        {
            ShowView(readersView);
        }

        private void btnLoans_Click(object sender, EventArgs e)
        {
            ShowView(loansView);
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            ShowView(historyView);
        }

        private void btnNotifications_Click(object sender, EventArgs e)
        {
            ShowView(notificationsView);
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ShowView(exportView);
        }

        private void lblAppTitle_Click(object sender, EventArgs e)
        {
        }
    }
}
