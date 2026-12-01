using System;
using System.Data;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.Write("Введіть вираз (наприклад, 5 + 5 * 10 + 4 / 2 - 3): ");
        string expression = Console.ReadLine();

        try
        {
            // Замінюємо кому на крапку на випадок введення дробових чисел
            expression = expression.Replace(',', '.');

            var table = new DataTable();
            var result = table.Compute(expression, string.Empty);

            Console.WriteLine($"Відповідь програми: {result}");
        }
        catch (Exception)
        {
            Console.WriteLine("Помилка: некоректний математичний вираз.");
        }
    }
}