using System.Text.Json;

// Просте консольне меню для виконання дій зі списком у довільному порядку.
public static class Menu
{
    // Основний цикл меню. Працює, поки користувач не вибере пункт 0.
    public static void Run(GamingStatisticsList list, string serializationFileName)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("MENU");
            Console.WriteLine("1 - Add item to beginning");
            Console.WriteLine("2 - Remove item from end");
            Console.WriteLine("3 - Show list");
            Console.WriteLine("4 - Read item by index");
            Console.WriteLine("5 - Change item by index");
            Console.WriteLine("6 - Show length");
            Console.WriteLine("7 - Iterate from first item");
            Console.WriteLine("8 - Sort by play time descending");
            Console.WriteLine("9 - Search completed RPG games under 100 hours");
            Console.WriteLine("10 - Save to JSON");
            Console.WriteLine("11 - Load from JSON");
            Console.WriteLine("0 - Exit");

            int choice = ConsoleInput.ReadInt("Choose an action: ", 0, 11);
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case 1:
                        list.AddToBeginning(ConsoleInput.ReadGamingStatistics());
                        Console.WriteLine("Item added. Updated list:");
                        ConsoleTablePrinter.PrintList(list);
                        break;
                    case 2:
                        ConsoleTablePrinter.PrintRemoved(list.RemoveFromEnd());
                        Console.WriteLine("Updated list:");
                        ConsoleTablePrinter.PrintList(list);
                        break;
                    case 3:
                        ConsoleTablePrinter.PrintList(list);
                        break;
                    case 4:
                        ConsoleTablePrinter.PrintSingle(list[ReadExistingIndex(list)]);
                        break;
                    case 5:
                        list[ReadExistingIndex(list)] = ConsoleInput.ReadGamingStatistics();
                        Console.WriteLine("Item changed. Updated list:");
                        ConsoleTablePrinter.PrintList(list);
                        break;
                    case 6:
                        Console.WriteLine($"Length: {list.Length}");
                        break;
                    case 7:
                        ConsoleTablePrinter.PrintByIterator(list);
                        break;
                    case 8:
                        list.SortByPlayTimeDescendingCocktailShaker();
                        Console.WriteLine("List sorted. Updated list:");
                        ConsoleTablePrinter.PrintList(list);
                        break;
                    case 9:
                        ConsoleTablePrinter.PrintSearchResults(list.FindCompletedRpgGamesUnder100Hours());
                        break;
                    case 10:
                        list.SaveToFile(ConsoleInput.ReadFilePath(serializationFileName));
                        Console.WriteLine("List saved.");
                        break;
                    case 11:
                        list = GamingStatisticsList.LoadFromFile(ConsoleInput.ReadFilePath(serializationFileName));
                        Console.WriteLine("List loaded. Updated list:");
                        ConsoleTablePrinter.PrintList(list);
                        break;
                    case 0:
                        Console.WriteLine("Program finished.");
                        return;
                }
            }
            catch (Exception ex) when (ex is InvalidOperationException ||
                                       ex is ArgumentOutOfRangeException ||
                                       ex is ArgumentNullException ||
                                       ex is FileNotFoundException ||
                                       ex is JsonException ||
                                       ex is UnauthorizedAccessException ||
                                       ex is IOException)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    // Зчитує індекс тільки тоді, коли список не порожній.
    private static int ReadExistingIndex(GamingStatisticsList list)
    {
        if (list.Length == 0)
        {
            throw new InvalidOperationException("The list is empty.");
        }

        return ConsoleInput.ReadInt("Enter index: ", 0, list.Length - 1);
    }
}
