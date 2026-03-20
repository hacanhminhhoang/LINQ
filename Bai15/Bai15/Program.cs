using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        List<int> dupNumbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };
        Console.WriteLine("Tên: Hà Cảnh Minh Hoàng - Mã sv: 2415053122219 - Lớp: 225LTC#02");
        var distinctNumbers = dupNumbers.Distinct().ToList();

        Console.WriteLine($"Bài 15 : Bỏ phần tử trùng : {string.Join(" ", distinctNumbers)}");
    }
}