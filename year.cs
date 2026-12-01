using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.Write("Введіть рік: ");
        if (int.TryParse(Console.ReadLine(), out int year))
        {
            bool isLeap = (year % 400 == 0) || (year % 4 == 0 && year % 100 != 0);

            if (isLeap)
            {
                Console.WriteLine($"{year} рік — високосний.");
            }
            else
            {
                Console.WriteLine($"{year} рік — НЕ високосний.");
            }
        }
        else
        {
            Console.WriteLine("Помилка: введіть коректне ціле число.");
        }
    }
}