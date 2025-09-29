using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LR6.Interfaces
{
    /// <summary>
    /// Представление наблюдаемого объекта
    /// </summary>
    public interface IObservable
    { 
        public void RegisterObserver(IObserver obs); // Добавление нового наблюдателя
        public void RemoveObserver(IObserver obs);   // Удаление нового наблюдателя
        public void NotifyObservers();  // Уведомление всех наблюдателей об изменении наблюдаемого объекта
    }
}
