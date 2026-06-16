// Клас описує один елемент даних, який зберігається у двозв'язному списку.
// Це "Gaming Statistics": жанр гри, кількість годин та ознака завершення.
public sealed class GamingStatistics
{
    public GameGenre GameGenre { get; set; }
    public int PlayTimeHours { get; set; }
    public bool Completed { get; set; }

    public GamingStatistics()
    {
    }

    // Конструктор одразу перевіряє коректність часу гри.
    public GamingStatistics(GameGenre gameGenre, int playTimeHours, bool completed)
    {
        if (playTimeHours < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(playTimeHours), "Play time cannot be negative.");
        }

        GameGenre = gameGenre;
        PlayTimeHours = playTimeHours;
        Completed = completed;
    }
}
