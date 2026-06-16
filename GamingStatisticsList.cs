using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

// Абстрактний тип даних: двозв'язний список ігрової статистики.
// Тут реалізовані всі операції з умови: додавання, видалення,
// індексатор, довжина, ітерація, сортування, пошук і JSON-серіалізація.
public sealed class GamingStatisticsList
{
    // Посилання на перший і останній вузли дають швидкий доступ до початку і кінця списку.
    private GameStatisticsNode? first;
    private GameStatisticsNode? last;

    // iterator використовується методами GetFirstValue і GetNextValue.
    private GameStatisticsNode? iterator;
    private int count;

    // Кількість вузлів у списку.
    public int Length => count;

    // Індексатор дозволяє читати або змінювати елемент за номером вузла.
    // Нумерація починається з 0, як вимагає завдання.
    public GamingStatistics this[int index]
    {
        get => GetNode(index).Value;
        set => GetNode(index).Value = value ?? throw new ArgumentNullException(nameof(value));
    }

    // Додає новий елемент саме на початок списку.
    public void AddToBeginning(GamingStatistics value)
    {
        GameStatisticsNode node = new(value);

        if (first is null)
        {
            first = node;
            last = node;
        }
        else
        {
            node.Next = first;
            first.Previous = node;
            first = node;
        }

        count++;
    }

    // Видаляє елемент з кінця списку і повертає видалене значення.
    public GamingStatistics RemoveFromEnd()
    {
        if (last is null)
        {
            throw new InvalidOperationException("Cannot remove an item from an empty list.");
        }

        GamingStatistics removedValue = last.Value;

        if (last.Previous is null)
        {
            first = null;
            last = null;
        }
        else
        {
            last = last.Previous;
            last.Next = null;
        }

        count--;
        iterator = null;
        return removedValue;
    }

    // Починає ручну ітерацію списку з першого елемента.
    public GamingStatistics GetFirstValue()
    {
        if (first is null)
        {
            throw new InvalidOperationException("The list is empty.");
        }

        iterator = first;
        return iterator.Value;
    }

    // Переходить до наступного елемента під час ручної ітерації.
    public GamingStatistics GetNextValue()
    {
        if (iterator?.Next is null)
        {
            throw new InvalidOperationException("There is no next item in the list.");
        }

        iterator = iterator.Next;
        return iterator.Value;
    }

    // Перевіряє, чи існує наступний елемент для ітерації.
    public bool HasNextValue()
    {
        return iterator?.Next is not null;
    }

    // Сортування "cocktail shaker sort" за кількістю годин у спадному порядку.
    // Значення вузлів міняються місцями, а самі посилання вузлів не перебудовуються.
    public void SortByPlayTimeDescendingCocktailShaker()
    {
        if (count < 2)
        {
            return;
        }

        bool swapped = true;
        GameStatisticsNode? left = first;
        GameStatisticsNode? right = last;

        while (swapped && left is not null && right is not null && left != right && left.Previous != right)
        {
            swapped = false;
            GameStatisticsNode? current = left;

            while (current is not null && current != right)
            {
                GameStatisticsNode next = current.Next!;
                if (current.Value.PlayTimeHours < next.Value.PlayTimeHours)
                {
                    SwapValues(current, next);
                    swapped = true;
                }

                current = next;
            }

            right = right.Previous;

            if (!swapped)
            {
                break;
            }

            swapped = false;
            current = right;

            while (current is not null && current != left)
            {
                GameStatisticsNode previous = current.Previous!;
                if (previous.Value.PlayTimeHours < current.Value.PlayTimeHours)
                {
                    SwapValues(previous, current);
                    swapped = true;
                }

                current = previous;
            }

            left = left.Next;
        }

        iterator = null;
    }

    // Пошук за умовою варіанта:
    // завершені RPG-ігри з часом проходження менше 100 годин.
    public List<GamingStatistics> FindCompletedRpgGamesUnder100Hours()
    {
        List<GamingStatistics> result = new();

        GameStatisticsNode? current = first;
        while (current is not null)
        {
            if (current.Value.GameGenre == GameGenre.RPG &&
                current.Value.Completed &&
                current.Value.PlayTimeHours < 100)
            {
                result.Add(current.Value);
            }

            current = current.Next;
        }

        return result;
    }

    // Перетворює список у звичайний List<T>, щоб його було зручно виводити або серіалізувати.
    public List<GamingStatistics> ToList()
    {
        List<GamingStatistics> values = new();
        GameStatisticsNode? current = first;

        while (current is not null)
        {
            values.Add(current.Value);
            current = current.Next;
        }

        return values;
    }

    // Зберігає значення АТД у JSON-файл.
    public void SaveToFile(string filePath)
    {
        JsonSerializerOptions options = CreateJsonOptions();
        string json = JsonSerializer.Serialize(ToList(), options);
        File.WriteAllText(filePath, json);
    }

    // Завантажує значення з JSON-файла та відновлює двозв'язний список.
    public static GamingStatisticsList LoadFromFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Serialization file was not found.", filePath);
        }

        JsonSerializerOptions options = CreateJsonOptions();
        List<GamingStatistics>? values = JsonSerializer.Deserialize<List<GamingStatistics>>(
            File.ReadAllText(filePath),
            options);

        if (values is null)
        {
            throw new InvalidOperationException("The file does not contain a valid list.");
        }

        GamingStatisticsList list = new();
        for (int i = values.Count - 1; i >= 0; i--)
        {
            list.AddToBeginning(values[i]);
        }

        return list;
    }

    // Повертає вузол за індексом і генерує виняток, якщо індекс неправильний.
    // Для швидкості пошук починається з ближчого краю: з початку або з кінця.
    private GameStatisticsNode GetNode(int index)
    {
        if (index < 0 || index >= count)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "List node index is out of range.");
        }

        GameStatisticsNode? current;

        if (index < count / 2)
        {
            current = first;
            for (int i = 0; i < index; i++)
            {
                current = current!.Next;
            }
        }
        else
        {
            current = last;
            for (int i = count - 1; i > index; i--)
            {
                current = current!.Previous;
            }
        }

        return current!;
    }

    // Допоміжний метод для сортування: міняє місцями значення двох вузлів.
    private static void SwapValues(GameStatisticsNode firstNode, GameStatisticsNode secondNode)
    {
        (firstNode.Value, secondNode.Value) = (secondNode.Value, firstNode.Value);
    }

    // Налаштування JSON: красивий формат і запис enum як тексту, а не числа.
    private static JsonSerializerOptions CreateJsonOptions()
    {
        JsonSerializerOptions options = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
        options.Converters.Add(new JsonStringEnumConverter());
        return options;
    }
}
