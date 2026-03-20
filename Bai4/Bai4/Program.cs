using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
        Console.WriteLine("Tên: Hà Cảnh Minh Hoàng - Mã sv: 2415053122219 - Lớp: 225LTC#02");
        var descNumbers = numbers.OrderByDescending(n => n).ToList();

        Console.WriteLine($"Bài 4 : Sắp xếp giảm dần : {string.Join(", ", descNumbers)}");
    }
}