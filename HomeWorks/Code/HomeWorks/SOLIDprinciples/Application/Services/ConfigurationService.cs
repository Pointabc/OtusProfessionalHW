using SOLIDprinciples.Application.Repositories;
using SOLIDprinciples.Entities;

namespace SOLIDprinciples.Application.Services;

// Не используется в проекте.
public class ConfigurationService : IConfigurationService
{
    private IConfigurationRepository _configurationRepository;
    public ConfigurationService(IConfigurationRepository configurationRepository)
    {
        _configurationRepository = configurationRepository;
    }

    public async Task<ConfigurationEntity?> GetConfiguration()
    {
        return await _configurationRepository.GetConfiguration();
    }

    public async Task CreateOrUpdateConfiguration(int minValue, int maxValue, int numberOfAttempts)
    {
        await _configurationRepository.CreateOrUpdateConfiguration(minValue, maxValue, numberOfAttempts);
    }
}
