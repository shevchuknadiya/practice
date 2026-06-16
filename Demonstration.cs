// Автоматична демонстрація виконання всіх пунктів завдання.
// Вона запускається перед меню, щоб одразу показати роботу АТД.
public static class Demonstration
{
    // Повертає список після демонстрації, щоб з ним можна було працювати в меню.
    public static GamingStatisticsList Run(string serializationFileName)
    {
        Console.WriteLine("VARIANT 25: Gaming Statistics");
        Console.WriteLine("Automatic demonstration of the bidirectional list ADT");
        Console.WriteLine();

        GamingStatisticsList list = new();

        Console.WriteLine("Step 1. Add several items to the beginning of the list.");
        list.AddToBeginning(new GamingStatistics(GameGenre.RPG, 78, true));
        ConsoleTablePrinter.PrintList(list);
        list.AddToBeginning(new GamingStatistics(GameGenre.Strategy, 125, false));
        ConsoleTablePrinter.PrintList(list);
        list.AddToBeginning(new GamingStatistics(GameGenre.RPG, 145, true));
        ConsoleTablePrinter.PrintList(list);
        list.AddToBeginning(new GamingStatistics(GameGenre.Action, 42, true));
        ConsoleTablePrinter.PrintList(list);
        list.AddToBeginning(new GamingStatistics(GameGenre.RPG, 51, true));
        ConsoleTablePrinter.PrintList(list);

        Console.WriteLine("Step 2. Remove several items from the end of the list.");
        ConsoleTablePrinter.PrintRemoved(list.RemoveFromEnd());
        ConsoleTablePrinter.PrintList(list);
        ConsoleTablePrinter.PrintRemoved(list.RemoveFromEnd());
        ConsoleTablePrinter.PrintList(list);

        Console.WriteLine("Step 3. Read and change a value by node index.");
        Console.WriteLine("Node with index 1 before change:");
        ConsoleTablePrinter.PrintSingle(list[1]);
        list[1] = new GamingStatistics(GameGenre.Simulator, 64, false);
        Console.WriteLine("List after changing node with index 1:");
        ConsoleTablePrinter.PrintList(list);

        Console.WriteLine("Step 4. Iterate through the list from the first item.");
        ConsoleTablePrinter.PrintByIterator(list);

        Console.WriteLine("Step 5. Search criteria: completed RPG games with less than 100 hours of play time.");
        ConsoleTablePrinter.PrintSearchResults(list.FindCompletedRpgGamesUnder100Hours());

        Console.WriteLine("Step 6. Sort by play time hours in descending order using cocktail shaker sort.");
        list.SortByPlayTimeDescendingCocktailShaker();
        ConsoleTablePrinter.PrintList(list);

        Console.WriteLine("Step 7. Serialize and deserialize the ADT values.");
        string filePath = Path.Combine(Environment.CurrentDirectory, serializationFileName);
        list.SaveToFile(filePath);
        Console.WriteLine($"Saved to: {filePath}");
        GamingStatisticsList restoredList = GamingStatisticsList.LoadFromFile(filePath);
        Console.WriteLine("List loaded from file:");
        ConsoleTablePrinter.PrintList(restoredList);

        return restoredList;
    }
}
