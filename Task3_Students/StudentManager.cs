using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Task3_Students
{
    public class StudentManager : IStudentManager
    {
        private List<Student> students = new List<Student>();

        public void AddStudent(Student student)
        {
            students.Add(student);
        }

        public bool RemoveStudent(string name)
        {
            var st = students.FirstOrDefault(s => s.Name == name);
            if (st != null)
            {
                students.Remove(st);
                return true;
            }
            return false;
        }

        public Student FindStudent(string name)
        {
            return students.FirstOrDefault(s => s.Name == name);
        }

        public void SortByGrade()
        {
            students = students.OrderByDescending(s => s.AverageGrade).ToList();
        }

        public void PrintAll()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                return;
            }

            foreach (var st in students)
                Console.WriteLine(st);
        }

    }
}
