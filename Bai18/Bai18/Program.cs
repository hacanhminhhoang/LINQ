using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public double Score { get; set; }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        List<Student> students = new List<Student>() {
            new Student{Id=1, Name="An", Score=8},
            new Student{Id=2, Name="Binh", Score=6},
            new Student{Id=3, Name="Chi", Score=9},
            new Student{Id=4, Name="Dung", Score=7}
        };
        Console.WriteLine("Tên: Hà Cảnh Minh Hoàng - Mã sv: 2415053122219 - Lớp: 225LTC#02");
        var groupedStudents = students.GroupBy(s =>
            s.Score >= 8 ? "Giỏi" :
            s.Score >= 6 ? "Khá" : "Trung bình"
        ).ToList();

        Console.WriteLine("Bài 18 : Xếp loại sinh viên :");
        foreach (var group in groupedStudents)
        {
            Console.WriteLine($"Nhóm {group.Key} : {string.Join(", ", group.Select(s => s.Name))}");
        }
    }
}