using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.Write("Введіть висоту трикутника: ");
        if (int.TryParse(Console.ReadLine(), out int height) && height > 0)
        {
            for (int i = 1; i <= height; i++)
            {
                // Виводимо пробіли зліва для вирівнювання по центру
                Console.Write(new string(' ', height - i));

                // Виводимо число i, повторене i разів через пробіл
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(i + (j < i ? " " : ""));
                }

                Console.WriteLine();
            }
        }
        else
        {
            Console.WriteLine("Помилка: введіть додатне ціле число.");
        }
    }
}