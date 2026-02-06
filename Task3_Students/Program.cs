using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task3_Students;


class Program
{
    static void Main()
    {
        StudentManager manager = new StudentManager();
        string file = "students.json";

        while (true)
        {
            Console.WriteLine("\n=== МЕНЮ УПРАВЛЕНИЯ СТУДЕНТАМИ ===");
            Console.WriteLine("1. Добавить студента");
            Console.WriteLine("2. Удалить студента");
            Console.WriteLine("3. Найти студента");
            Console.WriteLine("4. Отсортировать по среднему баллу");
            Console.WriteLine("5. Показать всех студентов");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите пункт: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Имя: ");
                    string name = Console.ReadLine();

                    Console.Write("Возраст: ");
                    int age = int.Parse(Console.ReadLine());

                    Console.Write("Группа: ");
                    string group = Console.ReadLine();

                    Console.Write("Средний балл: ");
                    double grade = double.Parse(Console.ReadLine());

                    manager.AddStudent(new Student
                    {
                        Name = name,
                        Age = age,
                        Group = group,
                        AverageGrade = grade
                    });
                    Console.WriteLine("Студент добавлен.");
                    break;

                case "2":
                    Console.Write("Введите имя: ");
                    if (manager.RemoveStudent(Console.ReadLine()))
                        Console.WriteLine("Удалено.");
                    else
                        Console.WriteLine("Студент не найден.");
                    break;

                case "3":
                    Console.Write("Введите имя: ");
                    var student = manager.FindStudent(Console.ReadLine());
                    Console.WriteLine(student != null ? student.ToString() : "Не найден.");
                    break;

                case "4":
                    manager.SortByGrade();
                    Console.WriteLine("Отсортировано.");
                    break;

                case "5":
                    manager.PrintAll();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неверный пункт.");
                    break;
            }
        }
    }
}
