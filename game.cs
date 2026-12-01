using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string[] questions =
        {
            "які кольори у прапору України?",
            "в якому місті знаходиться ДТЕУ?",
            "яка планета Сонячної системи найбільша?",
            "скільки байтів у одному кілобайті (за двійковою системою)?",
            "хто написав поему «Енеїда»?"
        };

        string[,] options =
        {
            { "1. жовтий і блакитний", "2. червоний і зелений", "3. чорний і жовтий", "4. зелений і фіолетовий" },
            { "1. Вінниця", "2. Київ", "3. Львів", "4. Одеса" },
            { "1. Марс", "2. Сатурн", "3. Юпітер", "4. Нептун" },
            { "1. 1000", "2. 512", "3. 2048", "4. 1024" },
            { "1. Тарас Шевченко", "2. Іван Котляревський", "3. Леся Українка", "4. Іван Франко" }
        };

        int[] correctAnswers = { 1, 2, 3, 4, 2 };
        int score = 0;

        for (int i = 0; i < questions.Length; i++)
        {
            Console.WriteLine($"Current User Score: {score}");
            Console.WriteLine($"Питання {i + 1}, {questions[i]}");

            for (int j = 0; j < 4; j++)
            {
                Console.WriteLine($"   {options[i, j]}");
            }

            Console.Write("Ваша відповідь (1-4): ");
            if (int.TryParse(Console.ReadLine(), out int userAnswer) && userAnswer == correctAnswers[i])
            {
                Console.WriteLine("Correct answer\n");
                score += 100;
            }
            else
            {
                Console.WriteLine("Wrong Answer");
                Console.WriteLine("Кінець програми.");
                return;
            }
        }

        Console.WriteLine($"Вітаємо! Ви відповіли на всі питання! Фінальний рахунок: {score}");
    }
}