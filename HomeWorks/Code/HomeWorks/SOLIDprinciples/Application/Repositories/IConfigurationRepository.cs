using SOLIDprinciples.Entities;

namespace SOLIDprinciples.Application.Repositories;

// Не используется в проекте.
public interface IConfigurationRepository
{
    /// <summary>
    /// Получить настройки.
    /// </summary>
    /// <returns>Настройки.</returns>
    Task<ConfigurationEntity?> GetConfiguration();

    /// <summary>
    /// Обновить настройки.
    /// </summary>
    /// <param name="minValue">Минимальное значение числа для угадывания.</param>
    /// <param name="maxValue">Максимальное значение числа для угадывания.</param>
    /// <param name="numberOfAttempts">Количесво попыток для игрока.</param>
    Task CreateOrUpdateConfiguration(int minValue, int maxValue, int numberOfAttempts);
}
