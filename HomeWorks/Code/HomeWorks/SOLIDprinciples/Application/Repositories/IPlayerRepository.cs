using SOLIDprinciples.Entities;

namespace SOLIDprinciples.Application.Repositories;

public interface IPlayerRepository
{
    /// <summary>
    /// Получить результаты всех игроков (Имя - Количество очков).
    /// </summary>
    /// <returns>Кортеж имя игрока и максимальное значение очков игрока.</returns>
    public Task<List<(string name, int score)>> GetPlayersResult();

    /// <summary>
    /// Создать игрока.
    /// </summary>
    /// <param name="name">Имя игрока.</param>
    /// <param name="score">Максимальное значение очков игрока.</param>
    /// <returns>Игрок.</returns>
    public Task<PlayerEntity?> Create(string? name, int score);

    /// <summary>
    /// Обновить данные игрока.
    /// </summary>
    /// <param name="player">Игрок.</param>
    public Task Update(PlayerEntity? player);

    /// <summary>
    /// Удалить игрока.
    /// </summary>
    /// <param name="playerName">Имя игрока.</param>
    public Task Delete(string? playerName);

    /// <summary>
    /// Получить конфигурацию игрока.
    /// </summary>
    /// <param name="playerName">Имя игрока.</param>
    /// <returns>Конфигурация игрока.</returns>
    public Task<ConfigurationEntity?> GetConfiguration(string? playerName);

    /// <summary>
    /// Получить всех игроков из репозитория.
    /// </summary>
    /// <returns>Игроки.</returns>
    public Task<List<PlayerEntity>> GetAll();

    /// <summary>
    /// Получить игрока по имени.
    /// </summary>
    /// <param name="playerName">Имя игрока.</param>
    /// <returns>Игрок.</returns>
    public Task<PlayerEntity?> GetPlayer(string? playerName);
}
