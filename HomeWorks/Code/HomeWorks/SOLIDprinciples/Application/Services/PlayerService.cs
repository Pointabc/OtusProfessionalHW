using SOLIDprinciples.Application.Repositories;
using SOLIDprinciples.Entities;

namespace SOLIDprinciples.Application.Services;

public class PlayerService : IPlayerService
{
    private PlayerRepository _playerRepository;

    public PlayerService(PlayerRepository playerRepository)
    {
        _playerRepository = playerRepository;
    }

    public async Task<PlayerEntity?> Create(string? playerName, int score)
    {
        return await _playerRepository.Create(playerName, score);
    }

    public async Task Delete(string? playerName)
    {
        await _playerRepository.Delete(playerName);
    }

    public async Task<List<PlayerEntity>> GetAll()
    {
        return await _playerRepository.GetAll();
    }

    public async Task<ConfigurationEntity> GetConfiguration(string playerName)
    {
        return await _playerRepository.GetConfiguration(playerName);
    }

    public async Task<PlayerEntity?> GetPlayer(string? playerName)
    {
        return await _playerRepository.GetPlayer(playerName);
    }

    public async Task<List<(string name, int score)>> GetPlayersResult()
    {
        return await _playerRepository.GetPlayersResult();
    }

    public async Task Update(PlayerEntity? player)
    {
        await _playerRepository.Update(player);
    }
}
