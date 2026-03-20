using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
        int sum = numbers.Sum();
        Console.WriteLine("Tên: Hà Cảnh Minh Hoàng - Mã sv: 2415053122219 - Lớp: 225LTC#02");
        Console.WriteLine($"Bài 16 : Tổng các số : {sum}");
    }
}