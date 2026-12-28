namespace SOLIDprinciples.Entities;

public class PlayerEntity
{
    /// <summary>
    /// Имя игрока.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Максимальное количество очков, полученных в игре.
    /// </summary>
    public int MaxScore { get; set; }

    /// <summary>
    /// Дата обновления.
    /// </summary>
    public DateTimeOffset DateUpdated { get; set; }

    /// <summary>
    /// Конфигурация игрока.
    /// </summary>
    public ConfigurationEntity PlayerConfiguration { get; set; }
}
