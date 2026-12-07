
using System.Collections.Generic;
using LibraryProject.Models;

namespace LibraryProject.Patterns.Strategy.Sorting
{
    public interface IBookSortStrategy
    {
        List<Book> Sort(List<Book> books, bool ascending);
    }
}
