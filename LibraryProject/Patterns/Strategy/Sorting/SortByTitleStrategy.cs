
using System.Collections.Generic;
using System.Linq;
using LibraryProject.Models;

namespace LibraryProject.Patterns.Strategy.Sorting
{
    public class SortByTitleStrategy : IBookSortStrategy
    {
        public List<Book> Sort(List<Book> books, bool ascending)
        {
            if (ascending)
            {
                return books
                    .OrderBy(book => book.Title)
                    .ToList();
            }

            return books
                .OrderByDescending(book => book.Title)
                .ToList();
        }
    }
}
