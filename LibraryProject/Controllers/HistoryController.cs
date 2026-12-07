
using System.Collections.Generic;
using System.Linq;
using LibraryProject.Models;

namespace LibraryProject.Controllers
{
    public class HistoryController
    {
        private readonly Library library;

        public HistoryController(Library library)
        {
            this.library = library;
        }

        public List<HistoryEntry> GetAllHistory()
        {
            return library.History
                .OrderByDescending(entry => entry.Date)
                .ToList();
        }

        public List<HistoryEntry> SearchHistory(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return GetAllHistory();

            return library.History
                .Where(entry =>
                    entry.Action.IndexOf(
                        query,
                        System.StringComparison.OrdinalIgnoreCase) >= 0
                    ||
                    entry.Description.IndexOf(
                        query,
                        System.StringComparison.OrdinalIgnoreCase) >= 0
                    ||
                    entry.LibrarianName.IndexOf(
                        query,
                        System.StringComparison.OrdinalIgnoreCase) >= 0
                )
                .OrderByDescending(entry => entry.Date)
                .ToList();
        }
    }
}
