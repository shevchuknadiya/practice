// Точка входу в програму.
// Тут налаштовується консоль, запускається демонстрація, а потім меню.
public static class Program
{
    private const string SerializationFileName = "gaming_statistics.json";

    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        GamingStatisticsList list = Demonstration.Run(SerializationFileName);
        Menu.Run(list, SerializationFileName);
    }
}
