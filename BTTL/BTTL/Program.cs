using System;
using System.Collections.Generic;
using System.Linq;
class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public string Khoa { get; set; }
    public double diemTB { get; set; }
    public int Nam { get; set; }
}
class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        List<Student> students = GenerateRandomStudents(50);
        Console.WriteLine("Tên: Hà Cảnh Minh Hoàng - Mã sv: 2415053122219 - Lớp: 225LTC#02");
        // 1. Max tuổi, min tuổi
        int maxAge = students.Max(s => s.Age);
        int minAge = students.Min(s => s.Age);
        Console.WriteLine($"\nBài 1: Max tuổi : {maxAge}, Min tuổi : {minAge}\n");
        // 2. Kiểm tra có sinh viên thuộc khoa CNS?
        bool hasCNS = students.Any(s => s.Khoa == "CNS");
        Console.WriteLine($"\nBài 2: Có sinh viên khoa CNS không : {hasCNS}\n");
        // 3. Lấy 10 sinh viên có điểm tb cao nhất khoa CNS
        var top10CNS = students.Where(s => s.Khoa == "CNS")
                               .OrderByDescending(s => s.diemTB)
                               .Take(10)
                               .ToList();

        Console.WriteLine("\nBài 3: Top 10 sinh viên điểm TB cao nhất khoa CNS :\n");
        int stt = 0;
        foreach (var s in top10CNS)
        {
            Console.WriteLine($"{stt+1}. Tên : {s.Name}, Điểm TB : {Math.Round(s.diemTB, 2)}, Khoa : {s.Khoa}");
            stt++;
        }
        stt = 0;
        // 4. Bỏ qua các sv năm cuối -> Lấy ds sv còn lại để hiển thị
        var remainingStudents = students.Where(s => s.Nam < 4).ToList();

        Console.WriteLine($"\nBài 4: Danh sách sinh viên không phải năm cuối (còn lại {remainingStudents.Count} sv) :\n");
        foreach (var s in remainingStudents)
        {
            Console.WriteLine($"{stt+1}. Tên : {s.Name}, Khoa : {s.Khoa}, Năm học : {s.Nam}");
            stt++;
        }
        Console.WriteLine("\n----------------Hết----------------\n");
    }

    static List<Student> GenerateRandomStudents(int count)
    {
        var rnd = new Random();
        string[] khoa = { "CNS", "Điện Tử", "Tự Động Hóa", "Hóa Học" };
        var list = new List<Student>();

        for (int i = 1; i <= count; i++)
        {
            list.Add(new Student
            {
                Id = i,
                Name = "SV" + i,
                Age = rnd.Next(18, 25),
                Khoa = khoa[rnd.Next(khoa.Length)],
                diemTB = rnd.NextDouble() * 10,
                Nam = rnd.Next(1, 5)
            });
        }
        return list;
    }
}