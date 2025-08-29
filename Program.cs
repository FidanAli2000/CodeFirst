using CodeFirst.Context;
using CodeFirst.Entities;

namespace CodeFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UniversityDB context = new UniversityDB();

            //Student student = new Student()
            //{
            //    FirstName = "Fazil",
            //    LastName = "Fazilli",
            //    Average = 9.5M
            //};
            //Student student2 = new Student()
            //{
            //    FirstName = "Laz",
            //    LastName = "Ziya",
            //    Average = 11.9M
            //};
            //Student student3 = new Student()
            //{
            //    FirstName = "Fikret",
            //    LastName = "Qoca",
            //    Average = 12
            //};  
            //context.Students.Add(student);
            //context.Students.Add(student2);
            //context.Students.Add(student3);
            //context.SaveChanges();

            //Teacher teacher = new Teacher()
            //{
            //    FirstName = "Ismayil",
            //    LastName = "Seyidmemmedli",
            //    Salary = 15000M
            //};
            //Teacher teacher2 = new Teacher()
            //{
            //    FirstName = "Nurlan",
            //    LastName = "Shirinov",
            //    Salary = 12000M
            //};
            //context.Teachers.Add(teacher);
            //context.Teachers.Add(teacher2);
            //context.SaveChanges();

            //Dean dean = new Dean()
            //{
            //    FirstName = "Kamran",
            //    LastName = "Aliyev"
            //};

            //context.Deans.Add(dean);
            //context.SaveChanges();

            //Faculty faculty = new Faculty()
            //{
            //    FacultyName = "Computer Science"
            //};
            //context.Faculties.Add(faculty);
            //context.SaveChanges();

    
            Department department = new Department()
            {
                DepartmentName = "Data Science",
            };
            context.Departments.Add(department);
            context.SaveChanges();

        }
    }
}
