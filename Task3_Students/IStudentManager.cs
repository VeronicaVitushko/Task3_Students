using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_Students
{
    internal interface IStudentManager
    {
        void AddStudent(Student student);
        bool RemoveStudent(string name);
        Student FindStudent(string name);
        void SortByGrade();
    }
}
