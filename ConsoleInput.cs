// Допоміжний клас для безпечного введення даних користувачем.
// Усі методи повторюють запит, поки користувач не введе коректне значення.
public static class ConsoleInput
{
    // Зчитує повний об'єкт GamingStatistics для додавання або зміни елемента.
    public static GamingStatistics ReadGamingStatistics()
    {
        GameGenre genre = ReadGenre();
        int playTimeHours = ReadInt("Enter play time hours: ", 0, int.MaxValue);
        bool completed = ReadBool("Is the game completed? (y/n): ");

        return new GamingStatistics(genre, playTimeHours, completed);
    }

    // Показує список жанрів і повертає вибраний користувачем жанр.
    public static GameGenre ReadGenre()
    {
        Console.WriteLine("Game genres:");
        foreach (GameGenre genre in Enum.GetValues<GameGenre>())
        {
            Console.WriteLine($"{(int)genre} - {genre}");
        }

        int value = ReadInt("Choose genre: ", 1, Enum.GetValues<GameGenre>().Length);
        return (GameGenre)value;
    }

    // Зчитує ціле число в заданих межах.
    public static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Enter an integer from {min} to {max}.");
        }
    }

    // Зчитує логічне значення: так/ні.
    public static bool ReadBool(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim().ToLowerInvariant();

            if (input is "y" or "yes" or "1" or "true")
            {
                return true;
            }

            if (input is "n" or "no" or "0" or "false")
            {
                return false;
            }

            Console.WriteLine("Enter y or n.");
        }
    }

    // Зчитує шлях до JSON-файла або використовує стандартну назву.
    public static string ReadFilePath(string defaultFileName)
    {
        Console.Write($"Enter file path or press Enter for {defaultFileName}: ");
        string? input = Console.ReadLine();
        return string.IsNullOrWhiteSpace(input)
            ? Path.Combine(Environment.CurrentDirectory, defaultFileName)
            : input;
    }
}
