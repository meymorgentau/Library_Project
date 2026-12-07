
using System;
using System.Windows.Forms;
using LibraryProject.Views.Books;
using LibraryProject.Views.Readers;

namespace LibraryProject
{
    public partial class MainForm : Form
    {
        private BooksView booksView;
        private ReadersView readersView;

        public MainForm()
        {
            InitializeComponent();

            booksView = new BooksView();
            readersView = new ReadersView();

            ShowView(booksView);

            btnBooks.Click += btnBooks_Click;
            btnReaders.Click += btnReaders_Click;
        }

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

        private void lblAppTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
