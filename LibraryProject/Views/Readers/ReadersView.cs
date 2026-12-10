
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using LibraryProject.Models;
using LibraryProject.Controllers;
using LibraryProject.Views.Dialogs;

namespace LibraryProject.Views.Readers
{
    public partial class ReadersView : UserControl
    {
        private ReaderController controller;

        public ReadersView(ReaderController controller)
        {
            InitializeComponent();

            this.controller = controller;

            btnAddReader.Click += btnAddReader_Click;
            btnEditReader.Click += btnEditReader_Click;
            btnDeleteReader.Click += btnDeleteReader_Click;
            txtReaderSearch.TextChanged += txtReaderSearch_TextChanged;

            RefreshReaders();
        }

        // Обновление таблицы читателей
        private void RefreshReaders()
        {
            List<Reader> readers = controller.GetAllReaders();

            string query = txtReaderSearch.Text.Trim().ToLower();

            if (!string.IsNullOrWhiteSpace(query))
            {
                readers = readers.Where(reader =>
                    reader.FullName.ToLower().Contains(query) ||
                    reader.TicketNumber.ToLower().Contains(query)
                ).ToList();
            }

            dgvReaders.DataSource = null;
            dgvReaders.DataSource = readers;

            if (dgvReaders.Columns["Id"] != null)
                dgvReaders.Columns["Id"].Visible = false;

            if (dgvReaders.Columns["FullName"] != null)
                dgvReaders.Columns["FullName"].HeaderText = "ФИО";

            if (dgvReaders.Columns["TicketNumber"] != null)
                dgvReaders.Columns["TicketNumber"].HeaderText =
                    "Номер билета";

            if (dgvReaders.Columns["Phone"] != null)
                dgvReaders.Columns["Phone"].HeaderText = "Телефон";

            if (dgvReaders.Columns["Email"] != null)
                dgvReaders.Columns["Email"].HeaderText =
                    "Электронная почта";

            lblReaderCount.Text =
                "Найдено читателей: " + readers.Count;
        }

        // Получение ID выбранного читателя
        private int GetSelectedReaderId()
        {
            if (dgvReaders.CurrentRow == null)
                return -1;

            return Convert.ToInt32(
                dgvReaders.CurrentRow.Cells["Id"].Value
            );
        }

        // Добавление читателя
        private void btnAddReader_Click(object sender, EventArgs e)
        {
            List<Reader> readers = controller.GetAllReaders();

            int newId = readers.Count == 0
                ? 1
                : readers.Max(reader => reader.Id) + 1;

            ReaderDialog dialog = new ReaderDialog(null, newId);

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    controller.AddReader(dialog.ReaderResult);
                    RefreshReaders();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.Message,
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        // Редактирование читателя
        private void btnEditReader_Click(object sender, EventArgs e)
        {
            int id = GetSelectedReaderId();

            if (id == -1)
            {
                MessageBox.Show(
                    "Выберите читателя для редактирования.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            Reader reader = controller.GetReaderById(id);

            if (reader == null)
                return;

            ReaderDialog dialog = new ReaderDialog(reader);

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    controller.UpdateReader(dialog.ReaderResult);
                    RefreshReaders();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.Message,
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        // Удаление читателя
        private void btnDeleteReader_Click(object sender, EventArgs e)
        {
            int id = GetSelectedReaderId();

            if (id == -1)
            {
                MessageBox.Show(
                    "Выберите читателя для удаления.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult result = MessageBox.Show(
                "Вы действительно хотите удалить выбранного читателя?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    controller.DeleteReader(id);
                    RefreshReaders();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.Message,
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        // Поиск читателей
        private void txtReaderSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshReaders();
        }

        private void lblReaderCount_Click(object sender, EventArgs e)
        {
        }
    }
}
