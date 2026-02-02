string Word = "мова";
int maxMistakes = 8;

HashSet<char> trueLetters = new HashSet<char>();
HashSet<char> falseLetters = new HashSet<char>();

while (true)
{
    Console.Clear();
    Console.WriteLine("Гра «Шибениця»");
    Console.WriteLine($"Помилки: {falseLetters.Count}/{maxMistakes}");
    Console.WriteLine("Невiрнi лiтери: " + string.Join(", ", falseLetters));
    Console.WriteLine();

    bool wordGuessed = true;
    foreach (char c in Word)
    {
        if (trueLetters.Contains(c))
            Console.Write(c + " ");
        else
        {
            Console.Write("_ ");
            wordGuessed = false;
        }
    }

    Console.WriteLine("\n");

    if (wordGuessed)
    {
        Console.WriteLine("Вiтаю! Ви вгадали слово!");
        break;
    }

    if (falseLetters.Count >= maxMistakes)
    {
        Console.WriteLine($"Ви програли! Загадане слово: {Word}");
        break;
    }

    Console.Write("Введiть лiтеру: ");
    string? input = Console.ReadLine();
    if (string.IsNullOrEmpty(input))
    {
        Console.WriteLine("Введiть одну лiтеру!");
        Console.ReadKey();
        continue;
    }
    input = input.ToLower();

    char letter = input[0];

    if (trueLetters.Contains(letter) || falseLetters.Contains(letter))
    {
        Console.WriteLine("Ви вже вводили цю лiтеру!");
        Console.ReadKey();
        continue;
    }

    if (Word.Contains(letter))
    {
        trueLetters.Add(letter);
    }
    else
    {
        falseLetters.Add(letter);
    }
}

Console.WriteLine("\nНатиснiть будь-яку клавiшу для виходу...");
Console.ReadKey();