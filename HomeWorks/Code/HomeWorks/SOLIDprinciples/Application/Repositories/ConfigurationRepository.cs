using Newtonsoft.Json;
using SOLIDprinciples.Entities;

namespace SOLIDprinciples.Application.Repositories;

// Не используется в проекте.
public class ConfigurationRepository : IConfigurationRepository
{
    public async Task<ConfigurationEntity?> GetConfiguration()
    {
        var currentDirectory = AppDomain.CurrentDomain.BaseDirectory;
        var configurationPath = Path.Combine(currentDirectory, Constants.ConfigurationFileName);
        var configurationText = File.ReadAllText(configurationPath);
        var configuration = JsonConvert.DeserializeObject<ConfigurationEntity>(configurationText);

        return configuration ?? throw new Exception("Не удалось получить конфигурацию из json файла.");
    }

    public async Task CreateOrUpdateConfiguration(int minValue, int maxValue, int numberOfAttempts)
    {
        var currentDirectory = AppDomain.CurrentDomain.BaseDirectory;
        string configurationPath = Path.Combine(currentDirectory, Constants.ConfigurationFileName);

        using StreamWriter jsonStream = File.CreateText(configurationPath);
        // Создаем объект, который будет форматироваться как json.
        Newtonsoft.Json.JsonSerializer jss = new Newtonsoft.Json.JsonSerializer();

        // Сериализуем объект в строку.
        jss.Serialize(jsonStream,
            new
            {
                MinValue = minValue,
                MaxValue = maxValue,
                NumberOfAttempts = numberOfAttempts,
                DateUpdated = DateTimeOffset.Now,
            });
    }
}
