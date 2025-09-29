using LR6.Interfaces;
using LR6.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LR6
{
    //Concrete Observer Class
    public class Deanery : IObserver, IDisposable
    {
        IObservable orioks;

        public Deanery(string name, IObservable obs)
        {
            Name = name;
            orioks = obs;
            orioks.RegisterObserver(this);
        }

        public string Name { get; set; }

        public void Update(object obj)
        {
            var report = (AcademicPerfomance)obj;

            Console.WriteLine($"Дата публикации успеваемости: {report.ReportDateTime}");
            if (report.ReportDateTime == null || report.IsReportOutdated())
                Console.WriteLine($"Оповещение от `{Name}` : текущая успеваемость устарела!\n");
            else
            {
                Console.WriteLine($"{Name} получил текущую успеваемость\n");
            }
        }

        public void StopCheckingPerfomance()
        {
            orioks.RemoveObserver(this);
            Dispose();
            GC.SuppressFinalize(this);
        }

        public void Dispose()
        {
            Console.WriteLine($"Observer {this.GetType()} was disposed\n");
        }
    }
}
