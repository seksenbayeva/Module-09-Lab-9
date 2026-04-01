namespace Lab9.Facade;

public class HomeTheaterFacade
{
    private readonly TV _tv = new();
    private readonly AudioSystem _audio = new();
    private readonly DVDPlayer _dvd = new();
    private readonly GameConsole _console = new();

    // Сценарий 1: Просмотр фильма
    public void WatchMovie(string movie)
    {
        Console.WriteLine("\n=== Начало просмотра фильма ===");
        _tv.TurnOn();
        _tv.SetChannel(1);
        _audio.TurnOn();
        _audio.SetVolume(30);
        _dvd.Play(movie);
    }

    // Сценарий 2: Выключение всей системы
    public void TurnOffAll()
    {
        Console.WriteLine("\n=== Выключение системы ===");
        _dvd.Stop();
        _audio.TurnOff();
        _tv.TurnOff();
    }

    // Сценарий 3: Запуск игры
    public void StartGame(string game)
    {
        Console.WriteLine("\n=== Запуск игровой сессии ===");
        _tv.TurnOn();
        _audio.TurnOn();
        _audio.SetVolume(50);
        _console.TurnOn();
        _console.LaunchGame(game);
    }

    // Прослушивание музыки
    public void ListenToMusic()
    {
        Console.WriteLine("\n=== Режим прослушивания музыки ===");
        _tv.TurnOn();
        _tv.SetAudioInput("AUX");
        _audio.TurnOn();
        _audio.SetVolume(40);
    }

    // Регулировка громкости через фасад
    public void SetVolume(int level)
    {
        Console.WriteLine("\n=== Регулировка громкости ===");
        _audio.SetVolume(level);
    }
}