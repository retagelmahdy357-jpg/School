using System.ComponentModel.DataAnnotations;

namespace School
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Students
            var students = new List<Student>
{
    new Student { Id = 1, Name = "Ahmed Ali", Age = 21, Department = "CS", GPA = 3.6 },
    new Student { Id = 2, Name = "Sara Mohamed", Age = 20, Department = "IT", GPA = 3.2 },
    new Student { Id = 3, Name = "Omar Hassan", Age = 22, Department = "CS", GPA = 2.8 },
    new Student { Id = 4, Name = "Mona Adel", Age = 19, Department = "IS", GPA = 3.9 },
    new Student { Id = 5, Name = "Youssef Kamal", Age = 23, Department = "CS", GPA = 2.4 },
    new Student { Id = 6, Name = "Aya Mostafa", Age = 21, Department = "IT", GPA = 3.5 },
    new Student { Id = 7, Name = "Hassan Mahmoud", Age = 24, Department = "IS", GPA = 1.9 },
    new Student { Id = 8, Name = "Nada Fathy", Age = 20, Department = "CS", GPA = 3.1 },
    new Student { Id = 9, Name = "Ali Samir", Age = 18, Department = "IT", GPA = 2.6 },
    new Student { Id = 10, Name = "Reem Tarek", Age = 22, Department = "IS", GPA = 3.7 },
    new Student { Id = 11, Name = "Amr Nabil", Age = 21, Department = "CS", GPA = 4.0 },
    new Student { Id = 12, Name = "Laila Ashraf", Age = 19, Department = "IT", GPA = 2.2 }
};

            // Courses
            var courses = new List<Course>
{
    new Course { Id = 1, Title = "C# Fundamentals", Credits = 3 },
    new Course { Id = 2, Title = "OOP", Credits = 4 },
    new Course { Id = 3, Title = "Databases", Credits = 3 },
    new Course { Id = 4, Title = "ASP.NET MVC", Credits = 4 },
    new Course { Id = 5, Title = "LINQ Deep Dive", Credits = 2 }
};

            // Enrollments
            var enrollments = new List<Enrollment>
{
    new Enrollment { StudentId = 1, CourseId = 1 },
    new Enrollment { StudentId = 1, CourseId = 2 },
    new Enrollment { StudentId = 2, CourseId = 1 },
    new Enrollment { StudentId = 2, CourseId = 3 },
    new Enrollment { StudentId = 3, CourseId = 2 },
    new Enrollment { StudentId = 4, CourseId = 4 },
    new Enrollment { StudentId = 4, CourseId = 5 },
    new Enrollment { StudentId = 6, CourseId = 3 },
    new Enrollment { StudentId = 6, CourseId = 4 },
    new Enrollment { StudentId = 8, CourseId = 1 },
    new Enrollment { StudentId = 10, CourseId = 2 },
    new Enrollment { StudentId = 10, CourseId = 3 },
    new Enrollment { StudentId = 11, CourseId = 5 }
};

            //Warm Up

            //1
            //var stu = students.Select(e => e.Name).ToList();
            //foreach(var student in stu)
            //{
            //    Console.WriteLine(student);
            //}


            //2
            //var stu2 = students.Select(x => new {x.Name,x.GPA}).ToList();
            //foreach (var student in stu2)
            //{
            //    Console.WriteLine(student.Name+"  "+student.GPA);
            //}


            //3
            //var stu = students.Any(e => e.GPA > 3.7);
            //Console.WriteLine(stu);


            //4
            //var stu = students.All(x => x.Age > 18);
            //Console.WriteLine(stu);



            //Level 1


            //1
            //var stu = students.Where(e=>e.Age > 20).ToList();
            //foreach (var student in stu)
            //{
            //    Console.WriteLine(student.Name+"  "+student.Age);
            //}


            //2
            //var stu=students.Where(x=>x.Department=="CS").ToList();
            //foreach(var student in stu)
            //{
            //    Console.WriteLine(student.Name+"  "+ student.Department);
            //}


            //3
            //var stu = students.Select(e=> new {e.Name, e.Department}).ToList();
            //foreach (var student in stu)
            //{
            //    Console.WriteLine(student.Name + "  " + student.Department);
            //}


            //4
            //var stu=students.OrderBy(x=>x.GPA).ToList();
            //foreach(var student in stu)
            //{
            //    Console.WriteLine(student.Name +"  "+ student.GPA);
            //}


            //5
            //var stu = students.OrderByDescending(x => x.GPA).ThenBy(x => x.Name).ToList();
            //foreach (var student in stu)
            //{
            //    Console.WriteLine(student.Name + "  " + student.GPA);
            //}


            //6
            //var stu=students.OrderByDescending(x=>x.GPA).Take(5).ToList();
            //foreach(Student student in stu)
            //{
            //    Console.WriteLine(student.Name+" "+student.GPA);
            //}


            //7
            //var stu = students.Any(e => e.GPA < 2);
            //Console.WriteLine(stu);


            ////8
            //var stu = students.All(e => e.GPA >= 2);
            //Console.WriteLine(stu);


            //9
            //var stu = students.Count();
            //Console.WriteLine(stu);


            //10
            //var stu=students.Where(x=>x.Name.Length>5).ToList();
            //foreach(var student in stu)
            //{
            //    Console.WriteLine(student.Name);
            //}




            //Level 2



            //1
            //var stu = students.Count();
            //Console.WriteLine(stu);


            //2
            //var stu = students.OrderByDescending(x => x.GPA).FirstOrDefault();
            //Console.WriteLine(stu.Name+" "+stu.GPA);


            //3
            //var stu = students.OrderByDescending(x => x.GPA).Last();
            //Console.WriteLine(stu.Name + " " + stu.GPA);


            //4
            //var stu=students.Average(x=>x.GPA);
            //Console.WriteLine(stu);


            //5
            //var stu = students.Where(e=> e.Department == "CS").Average(x => x.GPA);
            //Console.WriteLine(stu);


            //6
            //var stu=students.Sum(x=>x.GPA);
            //Console.WriteLine(stu);


            //7
            //double av = students.Average(x => x.GPA);
            //var stu = students.Where(e => e.GPA >= av).Count();
            //Console.WriteLine(stu);


            //8
            //var stu = students.OrderByDescending(x => x.GPA).Take(3).ToList();
            //foreach (var student in stu)
            //{
            //    Console.WriteLine(student.Name + " " + student.GPA);
            //}
            //var avg = stu.Average(x => x.GPA);
            //Console.WriteLine(avg);


            //9
            //var stu = students.OrderBy(x => x.GPA).Take(2);
            //var stut = students.Except(stu);
            //double avg = stut.Average(x => x.GPA);
            //Console.WriteLine(avg);


            //10
            //var stu=students.OrderByDescending(x=>x.GPA).Take(5).ToList();
            //foreach(Student student in stu)
            //{
            //    Console.WriteLine(student.Name +" "+ student.GPA);
            //}


            //11
            //var stu = students.Count;
            //if (stu > 20)
            //{
            //    Console.WriteLine("True");
            //}
            //else { Console.WriteLine("False"); }




            //level 3



            //1
            //var stu = students.GroupBy(x => x.Department).Select(e => new { Department = e.Key, Count = e.Count() }).ToList();
            //foreach (var student in stu)
            //{
            //     Console.WriteLine(student.Department +" "+student.Count);
            //}


            //2
            //var stu = students.GroupBy(x => x.Department).Select(x => new { Depatment = x.Key, Avg = x.Select(e => e.GPA).Average() }).ToList();
            //foreach (var student in stu)
            //{
            //    Console.WriteLine(student.Depatment + " " + student.Avg);
            //}


            //3
            var stu = students.GroupBy(s =>
            {
                if (s.GPA < 2.5)
                {
                    return "GPA < 2.5";
                }
                else if (s.GPA >= 2.5 && s.GPA <= 3.5)
                {
                    return "3.5 > GPA > 2.5";
                }
                else
                {
                    return "GPA > 3.5";
                }
            });
            foreach (var student in stu)
            {
                Console.WriteLine(student.Key);
                foreach(var s in student)
                {
                    Console.WriteLine("    "+s.Name+" "+s.GPA);
                }
            }


        }




    }
}
