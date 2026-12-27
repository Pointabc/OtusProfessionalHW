using SOLIDprinciples.Entities;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace SOLIDprinciples.Application.Repositories;

public class PlayerRepository : IPlayerRepository
{
    private static readonly string storageName = "players.json";
    public async Task<PlayerEntity?> Create(string? playerName, int score = 0)
    {
        // Проверяем, что имя не пустое.
        if (string.IsNullOrWhiteSpace(playerName))
        {
            Console.WriteLine("Имя игрока не должно быть пустым.");
            return null;
        }

        // Получаем список игроков из хранилища
        var players = await GetAll();
        var player = new PlayerEntity()
        {
            Name = playerName,
            MaxScore = score,
            DateUpdated = DateTime.UtcNow,
            PlayerConfiguration = new ConfigurationEntity(),
        };

        players.Add(player);
        await SavePlayersAsync(StoragePath, players);
        return player;
    }

    // Настраиваем опции один раз и переиспользуем (рекомендация Microsoft для производительности)
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        // Красивое форматирование с отступами
        WriteIndented = true,
        // Чтобы кириллица сохранялась как "Иван", а не "\u0418\u0432\u0430\u043D"
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
        // Игнорировать регистр при чтении ("name" сопоставится с "Name")
        PropertyNameCaseInsensitive = true
    };

    private static readonly string StoragePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, storageName);

    /// <summary>
    /// Записывает список игроков в JSON-файл.
    /// </summary>
    public async Task SavePlayersAsync(string filePath, List<PlayerEntity> players)
    {
        await using FileStream createStream = File.Create(filePath);
        await JsonSerializer.SerializeAsync(createStream, players, JsonOptions);
    }

    public async Task Delete(string? playerName)
    {
        if (string.IsNullOrWhiteSpace(playerName))
        {
            Console.WriteLine("Имя игрока не существует.");
            return;
        }

        var players = await GetAll();
        var player = players.Where(x => x.Name == playerName).FirstOrDefault();

        if (player == null)
        {
            Console.WriteLine("Имя игрока не существует.");
            return;
        }

        players.Remove(player);

        await SavePlayersAsync(StoragePath, players);
    }

    public async Task<List<PlayerEntity>> GetAll()
    {
        if (!Path.Exists(StoragePath))
            return [];

        await using FileStream openStream = File.OpenRead(StoragePath);

        var players = await JsonSerializer.DeserializeAsync<List<PlayerEntity>>(openStream, JsonOptions);

        return players ?? [];
    }

    public async Task<ConfigurationEntity?> GetConfiguration(string? playerName)
    {
        if (string.IsNullOrWhiteSpace(playerName))
            return null;

        var player = await GetPlayer(playerName);
        return player?.PlayerConfiguration;
    }

    public async Task<List<(string name, int score)>> GetPlayersResult()
    {
        var players = await GetAll();
        var results = new List<(string name, int score)>();

        foreach (var player in players)
        {
            results.Add((player.Name, player.MaxScore));
        }

        return results;
    }

    public async Task Update(PlayerEntity? player)
    {
        if (player == null)
            return;

        var players = await GetAll();

        foreach (var p in players)
        {
            if (p.Name == player.Name)
            {
                // Обновляем данные игрока.
                p.MaxScore = player.MaxScore;
                p.DateUpdated = DateTime.UtcNow;
                p.PlayerConfiguration = player.PlayerConfiguration;

                await SavePlayersAsync(StoragePath, players);
                break;
            }
        }
    }

    public async Task<PlayerEntity?> GetPlayer(string? playerName)
    {
        if (string.IsNullOrWhiteSpace(playerName))
            return null;

        var players = await GetAll();
        return players.Where(x => x.Name == playerName).FirstOrDefault();
    }
}
