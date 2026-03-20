using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        List<int> numbers = new List<int> { 8, 2, 5, 1, 7, 3, 6, 4 };
        Console.WriteLine("Tên: Hà Cảnh Minh Hoàng - Mã sv: 2415053122219 - Lớp: 225LTC#02");
        var ascNumbers = numbers.OrderBy(n => n).ToList();

        Console.WriteLine($"Bài 3 : Sắp xếp tăng dần : {string.Join(", ", ascNumbers)}");
    }
}