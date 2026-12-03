
using System.Collections.Generic;

namespace LibraryProject.Patterns.Observer
{
    public class LibrarySubject
    {
        private List<ILibraryObserver> observers;

        public LibrarySubject()
        {
            observers = new List<ILibraryObserver>();
        }

        // Подписка наблюдателя
        public void Attach(ILibraryObserver observer)
        {
            if (observer != null && !observers.Contains(observer))
            {
                observers.Add(observer);
            }
        }

        // Отписка наблюдателя
        public void Detach(ILibraryObserver observer)
        {
            if (observer != null)
            {
                observers.Remove(observer);
            }
        }

        // Оповещение всех наблюдателей
        public void Notify()
        {
            foreach (ILibraryObserver observer in observers)
            {
                observer.Update();
            }
        }
    }
}
