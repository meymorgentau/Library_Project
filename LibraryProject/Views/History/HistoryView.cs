
using System;
using System.Linq;
using System.Windows.Forms;
using LibraryProject.Models;
using LibraryProject.Controllers;

namespace LibraryProject.Views.History
{
    public partial class HistoryView : UserControl
    {
        private HistoryController controller;

        public HistoryView(HistoryController controller)
        {
            InitializeComponent();

            if (controller == null)
                throw new ArgumentNullException("controller");

            this.controller = controller;

            cmbHistoryFilter.SelectedIndex = 0;

            txtHistorySearch.TextChanged += txtHistorySearch_TextChanged;
            cmbHistoryFilter.SelectedIndexChanged += cmbHistoryFilter_SelectedIndexChanged;

            // Автоматическое обновление при открытии раздела
            VisibleChanged += HistoryView_VisibleChanged;

            RefreshHistory();
        }

        // Обновление при открытии экрана
        private void HistoryView_VisibleChanged(object sender, EventArgs e)
        {
            if (Visible)
                RefreshHistory();
        }

        // Обновление таблицы истории
        private void RefreshHistory()
        {
            var history = controller.GetAllHistory();

            // Поиск по тексту
            string search = txtHistorySearch.Text.Trim();

            if (!string.IsNullOrWhiteSpace(search))
            {
                history = history.Where(entry =>
                    (!string.IsNullOrEmpty(entry.Action) &&
                     entry.Action.IndexOf(search,
                         StringComparison.OrdinalIgnoreCase) >= 0)
                    ||
                    (!string.IsNullOrEmpty(entry.Description) &&
                     entry.Description.IndexOf(search,
                         StringComparison.OrdinalIgnoreCase) >= 0)
                    ||
                    (!string.IsNullOrEmpty(entry.LibrarianName) &&
                     entry.LibrarianName.IndexOf(search,
                         StringComparison.OrdinalIgnoreCase) >= 0)
                ).ToList();
            }

            // Фильтрация по типу операции
            string selectedFilter = cmbHistoryFilter.Text;

            if (selectedFilter != "Все операции" &&
                !string.IsNullOrEmpty(selectedFilter))
            {
                history = history.Where(entry =>
                    entry.Action == selectedFilter
                ).ToList();
            }

            // Подготавливаем данные для таблицы
            var rows = history.Select(entry => new
            {
                Id = entry.Id,
                Action = entry.Action,
                Description = entry.Description,
                Date = entry.Date.ToString("dd.MM.yyyy HH:mm"),
                LibrarianName = entry.LibrarianName
            }).ToList();

            dgvHistory.DataSource = null;
            dgvHistory.DataSource = rows;

            // Настраиваем заголовки столбцов
            if (dgvHistory.Columns["Id"] != null)
                dgvHistory.Columns["Id"].Visible = false;

            if (dgvHistory.Columns["Action"] != null)
                dgvHistory.Columns["Action"].HeaderText = "Операция";

            if (dgvHistory.Columns["Description"] != null)
                dgvHistory.Columns["Description"].HeaderText = "Описание";

            if (dgvHistory.Columns["Date"] != null)
                dgvHistory.Columns["Date"].HeaderText = "Дата и время";

            if (dgvHistory.Columns["LibrarianName"] != null)
                dgvHistory.Columns["LibrarianName"].HeaderText = "Библиотекарь";

            lblHistoryCount.Text = "Всего операций: " + history.Count;
        }

        // Поиск
        private void txtHistorySearch_TextChanged(object sender, EventArgs e)
        {
            RefreshHistory();
        }

        // Фильтрация
        private void cmbHistoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshHistory();
        }
    }
}
