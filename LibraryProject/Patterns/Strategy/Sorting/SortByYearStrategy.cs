
using System.Collections.Generic;
using System.Linq;
using LibraryProject.Models;

namespace LibraryProject.Patterns.Strategy.Sorting
{
    public class SortByYearStrategy : IBookSortStrategy
    {
        public List<Book> Sort(List<Book> books, bool ascending)
        {
            if (ascending)
            {
                return books
                    .OrderBy(book => book.PublicationYear)
                    .ToList();
            }

            return books
                .OrderByDescending(book => book.PublicationYear)
                .ToList();
        }
    }
}
