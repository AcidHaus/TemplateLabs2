using LR6.Interfaces;
using LR6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LR6
{
    // Concrete Observable class
    public class Orioks : IObservable
    {
        public AcademicPerfomance _ap;

        List<IObserver> observers;

        public Orioks()
        {
            _ap = new AcademicPerfomance();
            observers = new List<IObserver>();
        }

        public AcademicPerfomance AcademicPerfomance
        {
            get { return _ap; }
            set { _ap = value; }
        }

        public void NotifyObservers()
        {
            foreach (IObserver observer in observers)
            {
                Console.WriteLine($"Наблюдатель {observer.GetType()} получил новые данные об успеваемости\n");
                observer.Update(_ap);
            }
        }

        public void RegisterObserver(IObserver obs)
        {
            if (obs != null)
            {
                observers.Add(obs);
                Console.WriteLine($"В список наблюдателей класса {GetType()} добавлен объект {obs.GetType()}\n");
            }
            else
                throw new ArgumentNullException(nameof(obs));
        }

        public void RemoveObserver(IObserver obs)
        {
            if (obs != null)
                observers.Remove(obs);
            else
                throw new ArgumentNullException(nameof(obs));
        }

        public void PostNewPerfomance(string studentName)
        {
            _ap.ReportDateTime = GenerateRandDate();
            _ap.StudentsPerfomances.Add(new StudentPerfomance(studentName, StudentPerfomance.GenerateNewGrades()));
            NotifyObservers();
        }

        private DateTime GenerateRandDate()
        {
            Random random = new Random();
            DateTime datetime = new DateTime(2024, random.Next(2, 5), random.Next(1, 20), random.Next(0, 24), random.Next(0, 60), random.Next(0, 60));
            return datetime;
        }
    }
}
