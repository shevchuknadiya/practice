// Вузол двозв'язного списку.
// Він зберігає значення та посилання на попередній і наступний вузли.
public sealed class GameStatisticsNode
{
    public GamingStatistics Value { get; set; }
    public GameStatisticsNode? Previous { get; set; }
    public GameStatisticsNode? Next { get; set; }

    public GameStatisticsNode(GamingStatistics value)
    {
        Value = value ?? throw new ArgumentNullException(nameof(value));
    }
}
