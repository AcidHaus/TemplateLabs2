using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LR6.Models
{
    public class AcademicPerfomance
    {
        public AcademicPerfomance()
        {
            StudentsPerfomances = new List<StudentPerfomance>();
        }

        public DateTime ReportDateTime { get; set; }

        public List<StudentPerfomance> StudentsPerfomances;

        public bool IsReportOutdated()
        {
            int timeDifference = (int)(ReportDateTime - DateTime.Now).TotalDays;
            timeDifference = timeDifference < 0 ? timeDifference * (-1) : timeDifference;
            if (timeDifference > 7)
                return true;
            else
                return false;
        }

        public void PrintPerfomance()
        {
            foreach (var perfom in StudentsPerfomances)
                perfom.PrintPerfomance();
        }
    }
}
