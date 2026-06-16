// Клас відповідає тільки за виведення даних у консоль у вигляді таблиці.
// Логіка списку тут не змінюється, цей файл лише показує результат.
public static class ConsoleTablePrinter
{
    // Виводить увесь список разом із його довжиною.
    public static void PrintList(GamingStatisticsList list)
    {
        Console.WriteLine($"List length: {list.Length}");

        if (list.Length == 0)
        {
            Console.WriteLine("The list is empty.");
            Console.WriteLine();
            return;
        }

        PrintTableHeader();
        for (int i = 0; i < list.Length; i++)
        {
            PrintTableRow(i, list[i]);
        }

        Console.WriteLine();
    }

    // Виводить результати пошуку за умовою варіанта.
    public static void PrintSearchResults(List<GamingStatistics> results)
    {
        if (results.Count == 0)
        {
            Console.WriteLine("No items match the search criteria.");
            Console.WriteLine();
            return;
        }

        PrintTableHeader();
        for (int i = 0; i < results.Count; i++)
        {
            PrintTableRow(i, results[i]);
        }

        Console.WriteLine();
    }

    // Демонструє ітерацію через методи GetFirstValue і GetNextValue.
    public static void PrintByIterator(GamingStatisticsList list)
    {
        if (list.Length == 0)
        {
            Console.WriteLine("The list is empty.");
            Console.WriteLine();
            return;
        }

        PrintTableHeader();
        int index = 0;
        PrintTableRow(index, list.GetFirstValue());

        while (list.HasNextValue())
        {
            index++;
            PrintTableRow(index, list.GetNextValue());
        }

        Console.WriteLine();
    }

    // Виводить один елемент у табличному вигляді.
    public static void PrintSingle(GamingStatistics value)
    {
        PrintTableHeader();
        PrintTableRow(0, value);
        Console.WriteLine();
    }

    // Виводить елемент, який щойно був видалений з кінця списку.
    public static void PrintRemoved(GamingStatistics value)
    {
        Console.WriteLine("Removed item:");
        PrintSingle(value);
    }

    // Заголовок таблиці.
    private static void PrintTableHeader()
    {
        Console.WriteLine("+-------+------------+-----------------+------------+");
        Console.WriteLine("| Index | Genre      | PlayTime, hours | Completed  |");
        Console.WriteLine("+-------+------------+-----------------+------------+");
    }

    // Один рядок таблиці.
    private static void PrintTableRow(int index, GamingStatistics value)
    {
        Console.WriteLine(
            $"| {index,5} | {value.GameGenre,-10} | {value.PlayTimeHours,15} | {FormatCompleted(value.Completed),-10} |");
        Console.WriteLine("+-------+------------+-----------------+------------+");
    }

    // Перетворює bool на зрозумілий текст для таблиці.
    private static string FormatCompleted(bool completed)
    {
        return completed ? "Yes" : "No";
    }
}
