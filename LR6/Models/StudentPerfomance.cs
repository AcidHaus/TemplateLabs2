using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LR6.Models
{
    public class StudentPerfomance
    {
        public StudentPerfomance(string name, float[] grades) 
        {
            StudentName = name;
            StudentGrades = grades;
        }
        public string StudentName { get; set; }

        public float[] StudentGrades { get; set; }

        static public float[] GenerateNewGrades()
        {
            Random random = new Random();
            float[] grades = new float[10];

            for (int i = 0; i < grades.Length; i++)
            {
                grades[i] = (float)Math.Round(random.NextDouble() * 15, 1);
            }
            return grades;
        }

        public void PrintPerfomance()
        {
            Console.WriteLine($"Текущая успеваемость студента {StudentName}: ");
            foreach(var grade in StudentGrades)
                Console.Write(grade.ToString() + ' ');
            Console.WriteLine("\n");
        }
    }
}
