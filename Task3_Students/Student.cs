using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_Students
{
    public class Student : Person
    {

        public string Group { get; set; } = string.Empty;
        public double AverageGrade { get; set; }
        public override string ToString()
        {
            return $"Имя: {Name}, Возраст: {Age}, Группа: {Group}, Средний балл: {AverageGrade}";
        }

    }
}
