using SOLIDprinciples.Application.Services;
using SOLIDprinciples.Entities;
using static System.Console;

namespace SOLIDprinciples;

/// <summary>
/// Класс игры Угадай число.
/// </summary>
public class GameGuessTheNumber
{
    // TODO VS 25122026 возможно не нужно.
    private static IPlayerService _playerService;
    private int selectedPlayer = 0;
    private Dictionary<int, string> playerNumber = new Dictionary<int, string>();
    private static readonly Random _random = new();

    public GameGuessTheNumber(IPlayerService playerService)
    {
        _playerService = playerService;
    }

    public async Task Start()
    {
        await ShowRecords();
        ShowMenu();

        // Цикл игры.
        while (true)
        {
            Write("Введите команду: ");
            var userInput = ReadLine();

            switch (userInput)
            {
                // Выбрать игрока.
                case "1":
                    SelectPlayer();
                    break;
                // Создать игрока.
                case "2":
                    Write("Введите имя: ");
                    userInput = ReadLine(); 
                    await _playerService.Create(userInput);
                    WriteLine("Игрок создан.");
                    break;
                // Удалить игрока.
                case "3":
                    Write("Введите имя для удаления: ");
                    userInput = ReadLine();
                    await _playerService.Delete(userInput);
                    WriteLine("Введите команду [clear] для очистки и обновления списка.");
                    break;
                // Начать игру.
                case "4":
                    await StartGame();
                    break;
                // Изменить настройки.
                case "5":
                    await ChangeConfiguration();
                    break;
                // Очистить экран.
                case "clear":
                    Clear();
                    await ShowRecords();
                    ShowMenu();
                    break;
                // Выход.
                case "6":
                    return;
                default:
                    WriteLine("Неизвестная команда.");
                    break;
            }
        }
    }

    void ShowMenu()
    {
        WriteLine("Команды");
        WriteLine("1. Выбрать игрока.");
        WriteLine("2. Создать игрока.");
        WriteLine("3. Удалить игрока.");
        WriteLine("4. Начать игру.");
        WriteLine("5. Изменить настройки.");
        WriteLine("6. Выход.");
        WriteLine("clear - очистить экран.");
        WriteLine();
    }

    void SelectPlayer()
    {
        if (playerNumber.Count == 0)
        {
            WriteLine("Нет игроков для выбора.");
            return;
        }

        while (true)
        {
            Write("Выберите игрока (Введите порядковый номер из списка игроков): ");

            var playerInput = ReadLine();
            if (int.TryParse(playerInput, out int number) && number >= 1 && number <= playerNumber.Count)
            {
                selectedPlayer = number;
                break;
            }
        }

        WriteLine($"Выбран игрок {playerNumber[selectedPlayer]}");
    }

    async Task StartGame()
    {
        if (selectedPlayer == 0)
        {
            WriteLine("Выберите игрока перед стартом игры.");
            return;
        }

        // Вывести текущие настройки игрока (Имя, диапазон числа, количество попыток, последний рекорд и когда получен).
        var playerConfiguration = await _playerService.GetConfiguration(playerNumber[selectedPlayer]);
        WriteLine("Текущие настройки игрока:");
        WriteLine($"Минимальное значение числа: {playerConfiguration.MinValue}");
        WriteLine($"Максимальное значение числа: {playerConfiguration.MaxValue}");
        WriteLine($"Количесво попыток для игрока: {playerConfiguration.NumberOfAttempts}");
        WriteLine($"Дата обновления настроек: {playerConfiguration.DateUpdated}");

        // Создать загаданное число в диапазоне [playerConfiguration.MinValue] - [playerConfiguration.MaxValue].
        var chosenNumber = _random.Next(playerConfiguration.MinValue, playerConfiguration.MaxValue + 1);
        var attempts = 0;
        while (attempts < playerConfiguration.NumberOfAttempts)
        {
            Write("Введите загаданное число: ");
            var userInput = ReadLine();

            if (int.TryParse(userInput, out var number))
            {
                if (number < chosenNumber)
                    WriteLine("Загаданное число больше.");
                else if (number > chosenNumber)
                    WriteLine("Загаданное число меньше.");
                else
                {
                    WriteLine($"Вы угадали число: {chosenNumber}");

                    // Сохранить результат, если результат лучше.
                    var player = await _playerService.GetPlayer(playerNumber[selectedPlayer]);
                    if (player != null && player.MaxScore > attempts)
                    {
                        player.MaxScore = ++attempts;
                        await _playerService.Update(player);
                    }

                    WriteLine($"Вы выйграли игру. Угадали число за {attempts} попыток из {playerConfiguration.NumberOfAttempts}.");
                    return;
                }
            }

            attempts++;
        }

        WriteLine("Попытки закончились.");
    }

    async Task ChangeConfiguration()
    {
        if (selectedPlayer == 0)
        {
            WriteLine("Выберите игрока перед изменением настроек.");
            return;
        }

        // Вывести текущие настройки игрока (Имя, диапазон числа, количество попыток, последний рекорд и когда получен).
        var playerConfiguration = await _playerService.GetConfiguration(playerNumber[selectedPlayer]);
        WriteLine("Текущие настройки игрока:");
        WriteLine($"Минимальное значение числа: {playerConfiguration.MinValue}");
        WriteLine($"Максимальное значение числа: {playerConfiguration.MaxValue}");
        WriteLine($"Количесво попыток для игрока: {playerConfiguration.NumberOfAttempts}");
        WriteLine($"Дата обновления настроек: {playerConfiguration.DateUpdated}");

        var newConfiguration = new ConfigurationEntity();

        // Максимальное число для угадывания.
        while (true)
        {
            Write("Введите максимальное число для угадывания: ");
            var userInput = ReadLine();
            if (int.TryParse(userInput, out var number) && number > playerConfiguration.MinValue)
            {
                newConfiguration.MaxValue = number;
                break;
            }
        }

        // Количесво попыток для игрока.
        while (true)
        {
            Write("Введите количесво попыток для угадывания: ");
            var userInput = ReadLine();
            if (int.TryParse(userInput, out var number))
            {
                newConfiguration.NumberOfAttempts = number;
                break;
            }
        }

        // Обновить конфигурацию игрока.
        var player = await _playerService.GetPlayer(playerNumber[selectedPlayer]);
        if (player != null)
        {
            player.PlayerConfiguration = newConfiguration;
            await _playerService.Update(player);
        }

        Write("Настройки обновлены.");
    }

    async Task ShowRecords()
    {
        // Вывести 10 лучших результатов.
        var results = await _playerService.GetPlayersResult();

        if (results.Count != 0)
        {
            playerNumber.Clear();
            WriteLine("Рекорды");
            var number = 1;
            foreach (var result in results)
            {
                playerNumber.Add(number, result.name);
                WriteLine($"{number++}. {result.name} - {result.score}");
            }
        }
        else
            WriteLine("Результатов нет.");

        WriteLine();
    }
}
