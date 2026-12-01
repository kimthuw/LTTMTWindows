using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buoi2
{
    internal class Program
    {
        static void Main()
        {
            List<Student> students = new List<Student>
            {
                new Student { Id = 1, Name = "An",     Age = 16 },
                new Student { Id = 2, Name = "Bình",   Age = 14 },
                new Student { Id = 3, Name = "Anh",    Age = 18 },
                new Student { Id = 4, Name = "Chi",    Age = 17 },
                new Student { Id = 5, Name = "Dũng",   Age = 20 }
            };

            Console.WriteLine("a Danh sách học sinh:");
            PrintStudents(students);

            Console.WriteLine("\nb Học sinh từ 15 đến 18 tuổi:");
            var studentsFrom15To18 = students.Where(s => s.Age >= 15 && s.Age <= 18);
            PrintStudents(studentsFrom15To18);

            Console.WriteLine("\nc Học sinh có tên bắt đầu bằng chữ A:");
            var studentsNameStartsWithA = students.Where(s => s.Name.StartsWith("A", StringComparison.OrdinalIgnoreCase));
            PrintStudents(studentsNameStartsWithA);

            int totalAge = students.Sum(s => s.Age);
            Console.WriteLine($"\nd Tổng tuổi của tất cả học sinh: {totalAge}");

            Console.WriteLine("\ne Học sinh lớn tuổi nhất:");
            int maxAge = students.Max(s => s.Age);
            var oldestStudents = students.Where(s => s.Age == maxAge);
            PrintStudents(oldestStudents);

            Console.WriteLine("\nf Danh sách sau khi sắp xếp tuổi tăng dần:");
            var studentsSortedByAge = students.OrderBy(s => s.Age);
            PrintStudents(studentsSortedByAge);
        }

        static void PrintStudents(IEnumerable<Student> students)
        {
            foreach (Student student in students)
            {
                Console.WriteLine($"Id: {student.Id}, Tên: {student.Name}, Tuổi: {student.Age}");
            }
        }
    }
}
