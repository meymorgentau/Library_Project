
using System;
using System.Collections.Generic;
using LibraryProject.Models;
using LibraryProject.Patterns.Strategy.Sorting;

namespace LibraryProject.Controllers
{
    public class BookSortController
    {
        private IBookSortStrategy sortStrategy;

        public void SetStrategy(IBookSortStrategy strategy)
        {
            if (strategy == null)
                throw new ArgumentNullException("strategy");

            sortStrategy = strategy;
        }

        public List<Book> SortBooks(
            List<Book> books,
            bool ascending)
        {
            if (sortStrategy == null)
                throw new InvalidOperationException(
                    "Сначала необходимо выбрать стратегию сортировки."
                );

            if (books == null)
                throw new ArgumentNullException("books");

            return sortStrategy.Sort(books, ascending);
        }
    }
}
