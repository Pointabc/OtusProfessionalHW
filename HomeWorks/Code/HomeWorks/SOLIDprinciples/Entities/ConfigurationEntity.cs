namespace SOLIDprinciples.Entities;

/// <summary>
/// Настройки игры "Угадай число".
/// </summary>
public class ConfigurationEntity
{
    private static readonly Random _random = new();

    /// <summary>
    /// Минимальное значение числа для угадывания.
    /// </summary>
    public int MinValue { get; set; }

    /// <summary>
    /// Максимальное значение числа для угадывания.
    /// </summary>
    public int MaxValue { get; set; } = _random.Next(1, 101);

    /// <summary>
    /// Количесво попыток для игрока.
    /// </summary>
    public int NumberOfAttempts { get; set; } = _random.Next(1, 6);

    /// <summary>
    /// Дата обновления настроек.
    /// </summary>
    public DateTimeOffset DateUpdated { get; set; } = DateTimeOffset.Now;
}
